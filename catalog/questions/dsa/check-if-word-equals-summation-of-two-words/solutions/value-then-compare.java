class Solution {
    public boolean isSumEqual(String firstWord, String secondWord, String targetWord) {
        String[] words = {firstWord, secondWord, targetWord};
        long[] numbers = new long[3];  // the number each word makes
        for (int w = 0; w < 3; w++) {
            String word = words[w];
            long number = 0;
            for (int i = 0; i < word.length(); i++) {
                int digit = word.charAt(i) - 'a';  // a is 0, j is 9
                long shifted = number * 10;  // move the digits so far one place left
                number = shifted + digit;
            }
            numbers[w] = number;
        }
        long total = numbers[0] + numbers[1];
        return total == numbers[2];
    }
}
