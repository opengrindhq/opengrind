class Solution {
    public long countOfSubstrings(String word, int k) {
        String vowels = "aeiou";
        long total = 0;
        for (int start = 0; start < word.length(); start++) {
            boolean[] seen = new boolean[5];
            int distinct = 0, consonants = 0;
            int found = 0;  // substrings from this start that count
            for (int end = start; end < word.length(); end++) {
                int v = vowels.indexOf(word.charAt(end));
                if (v < 0) {
                    consonants++;
                } else if (!seen[v]) {
                    seen[v] = true;
                    distinct++;
                }
                if (consonants > k) break;
                if (consonants == k && distinct == 5) found++;
            }
            total += found;
        }
        return total;
    }
}
