public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        // first, create an empty list to hold the final list, to be returned at the end
        List<double> multiplesList = [];
        
        // create a for loop from number 1 to the ending number (int length)
        for (double i = 1; i <= length; i++)
        {
            // multiply these numbers by the target number (double number) and result add it to the list we created
            multiplesList.Add(number * i);   
        }

        // return list as array
        return multiplesList.ToArray(); 
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static List<int> RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        // first, I checkif the amount it's the same as the lenght, in that case, everything stays the same
        if (amount == data.Count)
        {
            return data;
        } 
        // if amount is less, then I take the last portion of the array, remove it and insert it at the begining
        else
        {
            //range will be given from total data.lenght - amount, and the amount of elements to take (amount)
            //get the portion to be moved
            List<int> portionToBeMoved = data.GetRange(data.Count - amount, amount);

            //remove the portion of data
            data.RemoveRange(data.Count - amount, amount);

            //insert the portion of data at the beggining
            data.InsertRange(0, portionToBeMoved);

            return data;

        }
    }
}
