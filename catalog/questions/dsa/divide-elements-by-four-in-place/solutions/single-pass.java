class Solution {
    public void divideByFourInPlace(int[] arr) {
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            int quotient = value / 4;
            // Test the quotient, not the value: 1, 2 and 3 also divide to 0.
            arr[i] = quotient > 0 ? quotient : -1;
        }
    }
}
