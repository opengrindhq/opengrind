class Solution {
    public long countOfSubstrings(String word, int k) {
        return atLeast(word, k) - atLeast(word, k + 1);
    }

    // Substrings with all five vowels and at least `need` consonants.
    private long atLeast(String word, int need) {
        int[] counts = new int[5];
        int missing = 5, consonants = 0, left = 0;
        long total = 0;
        for (int r = 0; r < word.length(); r++) {
            int v = vowelIndex(word.charAt(r));
            if (v >= 0) {
                if (counts[v]++ == 0) missing--;
            } else {
                consonants++;
            }
            while (missing == 0 && consonants >= need) {
                int gone = vowelIndex(word.charAt(left));
                left++;
                if (gone >= 0) {
                    if (--counts[gone] == 0) missing++;
                } else {
                    consonants--;
                }
            }
            // Every start before `left` is valid for this right end.
            total += left;
        }
        return total;
    }

    private static int vowelIndex(char c) {
        return "aeiou".indexOf(c);
    }
}
