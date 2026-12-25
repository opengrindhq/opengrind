class Solution {
    private static final String VOWELS = "aeiou";
    // What may follow a, e, i, o and u, in the order of VOWELS.
    private static final String[] ALLOWED_NEXT = {"e", "ai", "aeou", "iu", "a"};

    public int countVowelPermutation(int n) {
        final long MOD = 1000000007L;
        char[] word = new char[n];
        long count = 0;
        for (char first : VOWELS.toCharArray()) {
            word[0] = first;
            count += countRest(word, 1);
        }
        long total = count % MOD;
        return (int) total;
    }

    // Fills every place from k on in every way, and counts the full strings that keep the rules.
    private long countRest(char[] word, int k) {
        if (k == word.length) return isAllowed(word) ? 1 : 0;
        long count = 0;
        for (int v = 0; v < VOWELS.length(); v++) {
            word[k] = VOWELS.charAt(v);
            count += countRest(word, k + 1);
        }
        return count;
    }

    private boolean isAllowed(char[] word) {
        for (int k = 0; k + 1 < word.length; k++) {
            String next = ALLOWED_NEXT[VOWELS.indexOf(word[k])];
            if (next.indexOf(word[k + 1]) < 0) return false;
        }
        return true;
    }
}
