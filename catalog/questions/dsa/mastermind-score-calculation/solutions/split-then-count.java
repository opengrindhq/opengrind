class Solution {
    public int mastermindScore(String original, String guess) {
        int score = 0;
        int[] left = new int[128];
        for (int i = 0; i < original.length(); i++) {
            if (original.charAt(i) == guess.charAt(i)) score += 2;
            else left[original.charAt(i)]++;
        }
        for (int i = 0; i < guess.length(); i++) {
            char g = guess.charAt(i);
            if (original.charAt(i) != g && left[g] > 0) {
                score++;
                left[g]--;
            }
        }
        return score;
    }
}
