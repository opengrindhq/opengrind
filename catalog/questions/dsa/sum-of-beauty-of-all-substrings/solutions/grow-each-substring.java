class Solution {
    public int beautySum(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            for (int end = start; end < n; end++) {
                counts[s.charAt(end) - 'a']++;
                int hi = 0, lo = Integer.MAX_VALUE;
                for (int c : counts) {
                    if (c > 0) {
                        hi = Math.max(hi, c);
                        lo = Math.min(lo, c);
                    }
                }
                total += hi - lo;
            }
        }
        return total;
    }
}
