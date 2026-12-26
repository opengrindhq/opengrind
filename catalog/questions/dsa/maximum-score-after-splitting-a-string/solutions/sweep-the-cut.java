class Solution {
    public int maxScore(String s) {
        int n = s.length();
        int totalOnes = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') totalOnes++;
        }
        int zerosLeft = 0;
        int onesRight = totalOnes; // before the first cut, every character is on the right
        int best = 0;
        for (int cut = 1; cut < n; cut++) { // stops while the right part still holds a character
            char c = s.charAt(cut - 1); // the character the cut passes: it moves from the right part to the left
            if (c == '0') zerosLeft++;
            else onesRight--;
            int score = zerosLeft + onesRight;
            best = Math.max(best, score);
        }
        return best;
    }
}
