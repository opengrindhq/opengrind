class Solution {
    public long[] transformAfterK(int[] arr, int k) {
        long[] result = new long[arr.length];
        long largest = arr[0], smallest = arr[0];
        for (int x : arr) {
            largest = Math.max(largest, x);
            smallest = Math.min(smallest, x);
        }
        for (int i = 0; i < arr.length; i++) {
            if (k == 0) result[i] = arr[i];
            else if (k % 2 == 1) result[i] = largest - arr[i];  // the same as after one round
            else result[i] = arr[i] - smallest;                 // the same as after two rounds
        }
        return result;
    }
}
