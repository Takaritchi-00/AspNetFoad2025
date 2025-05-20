using AutoMapper;
using WebAPIFoad2025.Entities;
using WebAPIFoad2025.Helpers;
using WebAPIFoad2025.Models.UsersColis;
namespace WebAPIFoad2025.Services
{
    public interface IUsersColisService
    {
        IEnumerable<UsersColis> GetAll();
        UsersColis GetById(int id);
        void Create(CreateRequest model);
        void Update(int id, UpdateRequest model);
        void Delete(int id);
    }
    public class UsersColisService : IUsersColisService
    {
        private BdTracking01Context _context;
        private readonly IMapper _mapper;
        public UsersColisService(
        BdTracking01Context context,
        IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
public IEnumerable<UsersColis> GetAll()
        {
            return _context.UsersColis;
        }
        public UsersColis GetById(int id)
        {
            return getUsersColis(id);
        }
        public void Create(CreateRequest model)
        {
            // validate
            if (_context.UsersColis.Any(x => x.Email == model.Email))
                throw new AppException("User avec cet email '" + model.Email + "'existe deja");
                // map model to new user object
                var user = _mapper.Map<UsersColis>(model);
            // hash password
            //user.PasswordHash = BCrypt.HashPassword(model.Password);
            // save user
            _context.UsersColis.Add(user);
            _context.SaveChanges();
        }
        public void Update(int id, UpdateRequest model)
        {
            var user = getUsersColis(id);
            // validate
            if (model.Email != user.Email && _context.UsersColis.Any(x => x.Email ==
            model.Email))
                throw new AppException("User avec cet email '" + model.Email + "'existe deja");
                // hash password if it was entered
//if (!string.IsNullOrEmpty(model.Password))
//                user.PasswordHash = BCrypt.HashPassword(model.Password);
            // copy model to user and save
            _mapper.Map(model, user);
            _context.UsersColis.Update(user);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var user = getUsersColis(id);
            _context.UsersColis.Remove(user);
            _context.SaveChanges();
        }
        // helper methods
        private UsersColis getUsersColis(int id)
        {
            var user = _context.UsersColis.Find(id);
            if (user == null) throw new KeyNotFoundException("Ce User n'existe pas");
            return user;
        }
    }
    }
