class Solution {
    public int maxConsecutiveAnswers(String answerKey, int k) {
        int n = answerKey.length();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int t = 0, f = 0;
            for (int end = start; end < n; end++) {
                if (answerKey.charAt(end) == 'T') t++;
                else f++;
                int changes = Math.min(t, f);  // turn the letter there is less of into the other
                if (changes > k) break;
                int length = end - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
