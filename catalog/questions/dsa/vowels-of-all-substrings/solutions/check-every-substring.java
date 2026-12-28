class Solution {
    public long countVowels(String word) {
        long total = 0;
        for (int start = 0; start < word.length(); start++) {
            long vowels = 0; // vowels in word[start..end]
            for (int end = start; end < word.length(); end++) {
                if ("aeiou".indexOf(word.charAt(end)) >= 0) {
                    vowels++;
                }
                total += vowels;
            }
        }
        return total;
    }
}
