class Solution {
    public String getHint(String secret, String guess) {
        int bulls = 0;
        int[] secretLeft = new int[10];
        int[] guessLeft = new int[10];
        for (int i = 0; i < secret.length(); i++) {
            if (secret.charAt(i) == guess.charAt(i)) {
                bulls++;
            } else {
                secretLeft[secret.charAt(i) - '0']++;
                guessLeft[guess.charAt(i) - '0']++;
            }
        }
        int cows = 0;
        for (int d = 0; d < 10; d++) {
            int pairs = Math.min(secretLeft[d], guessLeft[d]); // each pair uses one d from each string
            cows += pairs;
        }
        return bulls + "A" + cows + "B";
    }
}
