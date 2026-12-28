class Solution {
    public long sumScores(String s) {
        int n = s.length();
        long total = 0;
        for (int start = 0; start < n; start++) {
            int score = 0;
            while (start + score < n && s.charAt(score) == s.charAt(start + score)) {
                score++;
            }
            total += score;
        }
        return total;
    }
}
