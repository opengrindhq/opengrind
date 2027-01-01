class Solution {
    public long[] transformAfterK(int[] arr, int k) {
        long[] values = new long[arr.length];
        for (int i = 0; i < arr.length; i++) values[i] = arr[i];
        for (int roundNo = 1; roundNo <= k; roundNo++) {
            long largest = values[0];
            for (long x : values) largest = Math.max(largest, x);
            for (int i = 0; i < values.length; i++) values[i] = largest - values[i];
        }
        return values;
    }
}
