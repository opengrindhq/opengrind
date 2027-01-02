class Solution {
    public long minimumCost(String s) {
        int n = s.length();
        long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            int leftCost = i + 1;       // flip 0..i
            int rightFrom = i + 1;
            int rightCost = n - rightFrom;  // flip rightFrom..n-1
            int paid = s.charAt(i) != s.charAt(rightFrom) ? Math.min(leftCost, rightCost) : 0;
            total += paid;
        }
        return total;
    }
}
