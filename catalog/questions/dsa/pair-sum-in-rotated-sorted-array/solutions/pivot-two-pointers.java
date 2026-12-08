class Solution {
    public boolean hasPairWithSum(int[] arr, int k) {
        int n = arr.length;
        int p = 0;
        for (int i = 1; i < n; i++) {
            if (arr[i] < arr[p]) p = i;
        }
        int lo = 0, hi = n - 1;
        while (lo < hi) {
            int s = arr[(p + lo) % n] + arr[(p + hi) % n];
            if (s == k) return true;
            if (s < k) lo++;
            else hi--;
        }
        return false;
    }
}
