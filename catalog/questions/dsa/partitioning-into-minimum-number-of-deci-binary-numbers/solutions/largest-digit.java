class Solution {
    public int minPartitions(String n) {
        int best = 0;
        for (int i = 0; i < n.length(); i++) {
            int digit = n.charAt(i) - '0';
            best = Math.max(best, digit);
        }
        return best;
    }
}
