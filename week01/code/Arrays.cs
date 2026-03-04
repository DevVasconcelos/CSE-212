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
        // Implementation plan (step-by-step):

        // 1) Validate the input to avoid negative length.
        // 2) Create an array with a size equal to the requested number of multiples.

        // 3) Define an accumulator variable with the initial value (number).

        // 4) Traverse the array from beginning to end:

        // - Store the current value in position i.

        // - Add number to the current value to generate the next multiple.

        // 5) Return the filled array.
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "The length cannot be negative.");
        }

        double[] result = new double[length];
        double currentMultiple = number;

        for (int i = 0; i < length; i++)
        {
            result[i] = currentMultiple;
            currentMultiple += number;
        }

        return result;  // replace this return statement with your own

    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // Implementation Plan (step-by-step):

        // 1) Validate the list to avoid null references.
        // 2) If the list is empty, there is nothing to rotate.
        // 3) Normalize the rotation with modulus (%) to handle full rotations:

        // normalizedAmount = amount % data.Count

        // 4) If normalizedAmount is 0, the list remains the same.

        // 5) Find the split index:

        // splitIndex = data.Count - normalizedAmount

        // 6) Split the "tail" of the list (the last elements that will go to the beginning)
        // using GetRange(splitIndex, normalizedAmount).

        // 7) Remove this tail from its original position with RemoveRange.

        // 8) Insert the tail at the beginning with InsertRange(0, tail).

        // 9) The original list will be rotated to the right.
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (data.Count == 0)
        {
            return;
        }

        int normalizedAmount = amount % data.Count;
        if (normalizedAmount == 0)
        {
            return;
        }

        int splitIndex = data.Count - normalizedAmount;
        List<int> tail = data.GetRange(splitIndex, normalizedAmount);

        data.RemoveRange(splitIndex, normalizedAmount);
        data.InsertRange(0, tail);
    }
}
