using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;


namespace Core
{ 
    public interface IDomainObject
    {
        int Id { get; set; }

    }
    public class Jerboa : IDomainObject
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public int JerboaColorId { get; set; }
        public virtual JerboaColor Color { get; set; }
        public int countOfTouches {
            get => _countOfTouches;
            set
            {
                if (value >= 0) 
                    _countOfTouches = value;
            }
        }
        public int countOfFeedings {
            get => _countOfFeedings;
            set
            {
                if (value >= 0) 
                    _countOfFeedings = value;
            }
        }

        private int _countOfTouches;
        private int _countOfFeedings;

    }

    public class JerboaColor : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Jerboa> Jerboas { get; set; }
        public JerboaColor()
        {
            Jerboas = new List<Jerboa>();
        }
    }
}
