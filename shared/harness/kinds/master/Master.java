/** Holds a secret word; the harness reads whether it was guessed within the allowed guesses. */
class Master {
    private final String secret;
    private final int guesses;
    private int calls;
    private boolean found;

    Master(String secret, int guesses) {
        this.secret = secret;
        this.guesses = guesses;
    }

    /** How many positions match the secret; -1 if the lengths differ or the guesses are used up. */
    public int guess(String word) {
        if (++calls > guesses || word.length() != secret.length()) return -1;
        int same = 0;
        for (int i = 0; i < word.length(); i++) if (word.charAt(i) == secret.charAt(i)) same++;
        if (same == secret.length()) found = true;
        return same;
    }
}
