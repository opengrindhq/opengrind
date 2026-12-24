class Solution {
    public String getHint(String secret, String guess) {
        int n = secret.length();
        int bulls = 0;
        for (int i = 0; i < n; i++) {
            if (secret.charAt(i) == guess.charAt(i)) bulls++;
        }
        boolean[] used = new boolean[n]; // secret positions that already made a cow
        int cows = 0;
        for (int i = 0; i < n; i++) {
            int partner = -1; // the secret position that guess[i] pairs with
            if (secret.charAt(i) == guess.charAt(i)) continue;
            for (int j = 0; j < n && partner == -1; j++) {
                if (!used[j] && secret.charAt(j) != guess.charAt(j) && secret.charAt(j) == guess.charAt(i)) {
                    partner = j;
                    used[j] = true;
                    cows++;
                }
            }
        }
        return bulls + "A" + cows + "B";
    }
}
