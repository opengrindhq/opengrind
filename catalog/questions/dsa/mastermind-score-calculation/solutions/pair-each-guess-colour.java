class Solution {
    public int mastermindScore(String original, String guess) {
        int n = original.length();
        int score = 0;
        boolean[] used = new boolean[n]; // original positions that already gave 1 point
        for (int i = 0; i < n; i++) {
            int point = 0;
            int partner = -1; // the original position that guess[i] pairs with
            if (original.charAt(i) == guess.charAt(i)) {
                point = 2;
            } else {
                for (int j = 0; j < n && partner == -1; j++) {
                    if (!used[j] && original.charAt(j) != guess.charAt(j) && original.charAt(j) == guess.charAt(i)) {
                        partner = j;
                        used[j] = true;
                        point = 1;
                    }
                }
            }
            score += point;
        }
        return score;
    }
}
