class Solution {
    public int kIncreasing(int[] arr, int k) {
        int n = arr.length;
        int kept = 0;
        int[] tails = new int[n];  // tails[j] is the smallest last value of a kept run of length j + 1
        for (int start = 0; start < k; start++) {
            int len = 0;
            for (int i = start; i < n; i += k) {
                // The first run end whose last value is larger than arr[i].
                int lo = 0, hi = len;
                while (lo < hi) {
                    int mid = (lo + hi) >>> 1;
                    if (tails[mid] <= arr[i]) {
                        lo = mid + 1;
                    } else {
                        hi = mid;
                    }
                }
                tails[lo] = arr[i];
                if (lo == len) len++;
            }
            kept += len;
        }
        return n - kept;
    }
}
