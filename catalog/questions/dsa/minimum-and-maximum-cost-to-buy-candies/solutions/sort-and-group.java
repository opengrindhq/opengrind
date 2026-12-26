class Solution {
    public List<Long> minMaxCandyCost(long[] costs, int k) {
        long[] a = costs.clone();
        Arrays.sort(a);
        int n = a.length;
        long least = 0;
        int lo = 0, hi = n - 1;
        while (lo <= hi) {
            long paid = a[lo];
            least += paid;
            lo++;
            hi -= k;
        }
        long most = 0;
        lo = 0;
        hi = n - 1;
        while (lo <= hi) {
            long paid = a[hi];
            most += paid;
            hi--;
            lo += k;
        }
        return Arrays.asList(least, most);
    }
}
