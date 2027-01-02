class Solution {
    public long minimumCost(String s) {
        int n = s.length();
        long least = (long) n * n; // more than any choice can cost
        for (int keep = 0; keep < n; keep++) {
            int[] paid = new int[n - 1];
            for (int i = 0; i + 1 < n; i++) {
                if (s.charAt(i) == s.charAt(i + 1)) paid[i] = 0;
                else if (i < keep) paid[i] = i + 1; // flip 0..i
                else paid[i] = n - i - 1;           // flip i+1..n-1
            }
            long cost = 0;
            for (int price : paid) cost += price;
            least = Math.min(least, cost);
        }
        return least;
    }
}
