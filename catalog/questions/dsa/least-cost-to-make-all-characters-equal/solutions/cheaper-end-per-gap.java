class Solution {
    public long minimumCost(String s) {
        int n = s.length();
        long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            if (s.charAt(i) != s.charAt(i + 1)) total += Math.min(i + 1, n - i - 1);
        }
        return total;
    }
}
