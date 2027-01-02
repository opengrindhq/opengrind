class Solution {
    public char kthCharacter(long k, int[] operations) {
        StringBuilder word = new StringBuilder("a");
        for (int operation : operations) {
            StringBuilder copy = new StringBuilder();
            for (int j = 0; j < word.length(); j++) {
                char letter = word.charAt(j);
                if (operation == 1) letter = letter == 'z' ? 'a' : (char) (letter + 1);
                copy.append(letter);
            }
            word.append(copy);  // the word is now twice as long
        }
        return word.charAt((int) (k - 1));
    }
}
