class Solution {
    public int bestGuess(int n, int rival) {
        int best = 1;
        int bestWins = 0;
        for (int guess = 1; guess <= n; guess++) {
            int wins = 0;
            for (int draw = 1; draw <= n; draw++) {
                if (Math.abs(draw - guess) < Math.abs(draw - rival)) wins++;  // a tie goes to the rival
            }
            // Strictly more, so the smallest of equal guesses stays.
            if (wins > bestWins) {
                best = guess;
                bestWins = wins;
            }
        }
        return best;
    }
}
