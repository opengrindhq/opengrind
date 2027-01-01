class Solution {
    public String sortLetters(String s) {
        StringBuilder upper = new StringBuilder(), lower = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c >= 'A' && c <= 'Z') upper.append(c);
            else if (c >= 'a' && c <= 'z') lower.append(c);
        }
        // Uppercase first, then lowercase, each part sorted on its own.
        char[] letters = (upper.toString() + lower).toCharArray();
        Arrays.sort(letters, 0, upper.length());
        Arrays.sort(letters, upper.length(), letters.length);

        char[] chars = s.toCharArray();
        int k = 0;  // the next letter to write
        for (int i = 0; i < chars.length; i++) {
            if (isLetter(chars[i])) chars[i] = letters[k++];
        }
        return new String(chars);
    }

    private boolean isLetter(char c) {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }
}
