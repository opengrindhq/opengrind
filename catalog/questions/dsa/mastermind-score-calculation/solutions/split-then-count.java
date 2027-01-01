class Solution {
    public int mastermindScore(String original, String guess) {
        int n = original.length();
        int score = 0;
        int[] left = new int[128]; // free colours in the original, by letter
        for (int i = 0; i < n; i++) {
            if (original.charAt(i) == guess.charAt(i)) score += 2;
            else left[original.charAt(i)]++;
        }
        for (int j = 0; j < n; j++) {
            if (original.charAt(j) == guess.charAt(j)) continue;
            char want = guess.charAt(j);
            int free = left[want];
            if (free > 0) {
                score++;
                left[want]--;
            }
        }
        return score;
    }
}
