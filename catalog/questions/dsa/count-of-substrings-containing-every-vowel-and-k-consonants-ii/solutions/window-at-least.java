class Solution {
    public long countOfSubstrings(String word, int k) {
        long atLeastK = atLeast(word, k);
        long more = atLeast(word, k + 1);
        return atLeastK - more;
    }

    // Substrings with all five vowels and at least `need` consonants.
    private long atLeast(String word, int need) {
        int[] counts = new int[5];
        int missing = 5, consonants = 0, left = 0;
        long total = 0;
        for (int right = 0; right < word.length(); right++) {
            int v = vowelIndex(word.charAt(right));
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
            total += left;  // every start before `left` works for this end
        }
        return total;
    }

    private static int vowelIndex(char c) {
        return "aeiou".indexOf(c);
    }
}
