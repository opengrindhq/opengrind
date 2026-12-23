class Solution {
    public char nextGreatestLetter(char[] letters, char target) {
        for (int i = 0; i < letters.length; i++) {
            char letter = letters[i];
            if (letter > target) return letter;
        }
        return letters[0];
    }
}
