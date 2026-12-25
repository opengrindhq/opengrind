class Solution {
    public int numSub(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        long total = 0;
        for (int start = 0; start < n; start++) {
            long found = 0;
            int end = start;
            while (end < n && s.charAt(end) == '1') {
                found++;
                end++;
            }
            total += found;
        }
        return (int) (total % MOD);
    }
}
