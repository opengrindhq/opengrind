class Solution {
    public char kthCharacter(int k) {
        StringBuilder word = new StringBuilder("a");
        while (word.length() < k) {
            int size = word.length();
            for (int i = 0; i < size; i++) {
                int shift = (word.charAt(i) - 'a' + 1) % 26;  // z wraps around to a
                word.append((char) ('a' + shift));
            }
        }
        return word.charAt(k - 1);
    }
}
