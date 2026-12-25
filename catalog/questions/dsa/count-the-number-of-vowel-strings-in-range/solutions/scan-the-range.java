class Solution {
    public int vowelStrings(String[] words, int left, int right) {
        String vowels = "aeiou";
        int count = 0;
        for (int i = left; i <= right; i++) {
            String word = words[i];
            // A one-letter word gives the same letter twice.
            char first = word.charAt(0);
            char last = word.charAt(word.length() - 1);
            if (vowels.indexOf(first) >= 0 && vowels.indexOf(last) >= 0) {
                count++;
            }
        }
        return count;
    }
}
