using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoOOP03
{
    internal class Car
    {
        #region Attrbiutes
        private int id = default;
        private string? model = default;
        private double speed = default;

        #endregion



        #region Properties
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string? Model
        {
            get { return model; }
            set { model = value; }
        }
        public double Speed
        {
            get { return speed; }
            set { speed = value; }
        }
        #endregion



        #region Constructors
        //public Car()
        //{
        //    Id = 0;
        //    Model = "Unknown";
        //    Speed = 0.0;

        //}
        public Car(int id, string model, double speed)
        {
            this.id = id;
            this.model = model;
            this.speed = speed;
        }

        public Car(int id, string? model) : this(id, "BYD", 230)
        {
            //this.id = id;
            //this.model = model;
            //this.speed = 400; // Default speed
        }

        public Car(int id)
        {
            this.id = id;
            this.model = "Unknown"; // Default model
            this.speed = 400; // Default speed
        }
        public Car()
        {
            // Default constructor
            this.id = 0;
            this.model = "Unknown";
            this.speed = 0.0;
        }



        #endregion



        #region methods
        public override string ToString()
        {
            return $"Id: {Id} \nModel: {Model}\nSpeed: {Speed}";
        }

        #endregion
    }
}
