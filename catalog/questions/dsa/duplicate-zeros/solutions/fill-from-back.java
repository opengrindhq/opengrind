class Solution {
    public void duplicateZeros(int[] arr) {
        int n = arr.length;
        int zeros = 0;
        for (int x : arr) {
            if (x == 0) zeros++;
        }
        int src = n - 1, dst = n - 1 + zeros;
        while (src >= 0) {
            if (dst < n) arr[dst] = arr[src];
            dst--;
            if (arr[src] == 0) {
                if (dst < n) arr[dst] = 0;
                dst--;
            }
            src--;
        }
    }
}
