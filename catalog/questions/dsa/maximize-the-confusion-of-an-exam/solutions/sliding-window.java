class Solution {
    public int maxConsecutiveAnswers(String answerKey, int k) {
        int t = 0, f = 0, left = 0, best = 0;
        for (int right = 0; right < answerKey.length(); right++) {
            if (answerKey.charAt(right) == 'T') t++;
            else f++;
            while (Math.min(t, f) > k) {
                if (answerKey.charAt(left) == 'T') t--;
                else f--;
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
