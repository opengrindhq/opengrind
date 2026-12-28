class Solution {
    public long countVowels(String word) {
        int n = word.length();
        long total = 0;
        for (int i = 0; i < n; i++) {
            char letter = word.charAt(i);
            if ("aeiou".indexOf(letter) >= 0) {
                long starts = i + 1; // a substring holding this vowel starts at 0..i
                long ends = n - i;   // and ends at i..n-1
                long share = starts * ends; // can pass the int limit on its own
                total += share;
            }
        }
        return total;
    }
}
