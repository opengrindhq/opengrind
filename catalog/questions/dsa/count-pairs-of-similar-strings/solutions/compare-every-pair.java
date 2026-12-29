class Solution {
    // One bit for each letter the word uses: a is bit 0, z is bit 25.
    private int lettersOf(String word) {
        int letters = 0;
        for (int k = 0; k < word.length(); k++) {
            letters |= 1 << (word.charAt(k) - 'a');
        }
        return letters;
    }

    public int similarPairs(String[] words) {
        int pairs = 0;
        for (int i = 0; i < words.length - 1; i++) {
            for (int j = i + 1; j < words.length; j++) {
                int left = lettersOf(words[i]);
                int right = lettersOf(words[j]);
                if (left == right) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
}
