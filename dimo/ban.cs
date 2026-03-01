using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dimo
{
    internal class bank
    {
        #region fields
        private string _owner;
        private double _balance;
        private int _accountNumber;
        #endregion
        #region encapsulation
        //public double getBalance()
        //{ return _balance;
        //}
        //public void setBalance(double value) {
        //    if (value >= 0)
        //        _balance = value;

        //}
        //public int getAccountNumber()//read only
        //{
        //    return _accountNumber;
        //}
        //public void setowner(string value)//write only
        //{
        //                if (!string.IsNullOrWhiteSpace(value))
        //        _owner = value;
        //}
        #endregion
        #region properties and encapsulation
        //public double Balance
        //{
        //    get { return _balance; }
        //    set { if (value >= 0) _balance = value; }
        //}
        //public int AccountNumber
        //{
        //    get { return _accountNumber; }
        //}
        //public string Owner
        //{
        //    set { if (!string.IsNullOrWhiteSpace(value)) _owner = value; }
        //}



        #endregion
        #region auto properties
        //clr will create a private field for us and we can use the property directly without worrying about the underlying field
        //public double Balance { get; private set; }
        // public int AccountNumber { get; set; }
        //public bool IsActive
        //{
        //    get { return Balance > 0; }

        //}
        //public string owner { get; init; }
        #endregion





    }
}
