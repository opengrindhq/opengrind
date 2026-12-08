class Solution {
    public boolean isSumEqual(String firstWord, String secondWord, String targetWord) {
        return value(firstWord) + value(secondWord) == value(targetWord);
    }

    public long value(String word) {
        long number = 0;
        for (char letter : word.toCharArray()) {
            number = number * 10 + (letter - 'a');
        }
        return number;
    }
}
