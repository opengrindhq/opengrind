class Solution {
    public int maxConsecutiveAnswers(String answerKey, int k) {
        int t = 0, f = 0, left = 0, best = 0;
        for (int right = 0; right < answerKey.length(); right++) {
            char ch = answerKey.charAt(right);
            if (ch == 'T') t++;
            else f++;
            int changes = Math.min(t, f);  // turn the letter there is less of into the other
            while (changes > k) {
                if (answerKey.charAt(left) == 'T') t--;
                else f--;
                left++;
                changes = Math.min(t, f);
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
