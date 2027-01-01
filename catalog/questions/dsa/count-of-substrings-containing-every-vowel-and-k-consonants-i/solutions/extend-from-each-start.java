class Solution {
    public int countOfSubstrings(String word, int k) {
        final String vowels = "aeiou";
        int total = 0;
        int n = word.length();
        for (int start = 0; start < n; start++) {
            int mask = 0;
            int consonants = 0;
            int found = 0;
            for (int end = start; end < n; end++) {
                int p = vowels.indexOf(word.charAt(end));
                if (p >= 0) {
                    mask |= 1 << p;
                } else {
                    consonants++;
                    if (consonants > k) {
                        break; // every longer substring holds these consonants too
                    }
                }
                if (consonants == k && mask == 31) {
                    found++;
                }
            }
            total += found;
        }
        return total;
    }
}
