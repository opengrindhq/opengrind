class Solution {
    public long countVowels(String word) {
        long n = word.length();
        long total = 0;
        for (int i = 0; i < word.length(); i++) {
            if ("aeiou".indexOf(word.charAt(i)) >= 0) {
                total += (i + 1) * (n - i);
            }
        }
        return total;
    }
}
