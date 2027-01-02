class Solution {
    public void divideByFourInPlace(int[] arr) {
        int[] result = new int[arr.length];
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            int quotient = value / 4;
            result[i] = quotient > 0 ? quotient : -1;
        }
        // Copy into arr itself; "arr = result" would leave the caller's array unchanged.
        for (int i = 0; i < arr.length; i++) {
            arr[i] = result[i];
        }
    }
}
