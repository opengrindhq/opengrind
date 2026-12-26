class Solution {
    public int maxScore(String s) {
        int n = s.length();
        int best = 0;
        for (int cut = 1; cut < n; cut++) { // the left part is the first `cut` characters
            int zerosLeft = 0;
            int onesRight = 0;
            for (int i = 0; i < n; i++) {
                if (i < cut && s.charAt(i) == '0') zerosLeft++;
                else if (i >= cut && s.charAt(i) == '1') onesRight++;
            }
            int score = zerosLeft + onesRight;
            best = Math.max(best, score);
        }
        return best;
    }
}
