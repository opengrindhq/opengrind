class Solution {
    public int longestWellPerforming(int[] hours) {
        int best = 0;
        int n = hours.length;
        for (int i = 0; i < n; i++) {
            int score = 0;
            int longest = 0; // the longest good interval with exactly i days before it
            for (int j = i; j < n; j++) {
                score += hours[j] > 8 ? 1 : -1;
                if (score > 0) {
                    longest = j - i + 1;
                }
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
