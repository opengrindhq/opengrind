class Solution {
    public void duplicateZeros(int[] arr) {
        int n = arr.length;
        int zeros = 0;
        for (int x : arr) {
            if (x == 0) zeros++;
        }
        // The final layout has n + zeros slots. Fill it from the back, reading the original values.
        int src = n - 1, dst = n - 1 + zeros;
        while (src >= 0) {
            int value = arr[src];
            if (dst < n) arr[dst] = value;
            dst--;
            if (value == 0) {
                if (dst < n) arr[dst] = 0;
                dst--;
            }
            src--;
        }
    }
}
