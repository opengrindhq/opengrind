class Solution {
    public int missingNumber(int[] arr) {
        int n = arr.length;
        long first = arr[0];
        long step = (arr[n - 1] - first) / n; // n values seen plus one missing: n steps from first to last
        for (int i = 0; i < n; i++) {
            long value = arr[i];
            long expected = first + i * step;
            if (value != expected) {
                return (int) expected;
            }
        }
        return arr[n - 1]; // never reached: the last value always comes after the gap
    }
}
