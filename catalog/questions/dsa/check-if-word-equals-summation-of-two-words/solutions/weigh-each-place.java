class Solution {
    public boolean isSumEqual(String firstWord, String secondWord, String targetWord) {
        String[] words = {firstWord, secondWord, targetWord};
        long[] numbers = new long[3];  // the number each word makes
        for (int w = 0; w < 3; w++) {
            String word = words[w];
            long number = 0;
            for (int i = 0; i < word.length(); i++) {
                int digit = word.charAt(i) - 'a';  // a is 0, j is 9
                int right = word.length() - 1 - i;  // letters to its right
                long place = 1;
                for (int k = 0; k < right; k++) {
                    place *= 10;
                }
                long part = digit * place;
                number += part;
            }
            numbers[w] = number;
        }
        long total = numbers[0] + numbers[1];
        return total == numbers[2];
    }
}
