class Solution {
    public int minMaxSpread(int[] photos, int k) {
        int[] a = photos.clone();
        Arrays.sort(a);
        int low = 0, high = a[a.length - 1] - a[0];
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (feasible(a, k, mid)) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    private boolean feasible(int[] a, int k, int limit) {
        int n = a.length;
        int[] ok = new int[n + 1];
        int[] prefix = new int[n + 2];
        ok[0] = 1;
        prefix[1] = 1;
        int lo = 0;
        for (int i = 1; i <= n; i++) {
            if (i >= k) {
                while (a[i - 1] - a[lo] > limit) lo++;
                if (lo <= i - k && prefix[i - k + 1] - prefix[lo] > 0) ok[i] = 1;
            }
            prefix[i + 1] = prefix[i] + ok[i];
        }
        return ok[n] == 1;
    }
}
