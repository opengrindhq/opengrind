class Solution {
    public int[] answerQueries(int[] nums, int[] queries) {
        int[] pref = nums.clone();
        Arrays.sort(pref);
        for (int i = 1; i < pref.length; i++) {
            pref[i] += pref[i - 1];
        }
        int[] ans = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            int lo = 0;
            int hi = pref.length;
            while (lo < hi) {
                int mid = lo + (hi - lo) / 2;
                if (pref[mid] <= q) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            ans[i] = lo;
        }
        return ans;
    }
}
