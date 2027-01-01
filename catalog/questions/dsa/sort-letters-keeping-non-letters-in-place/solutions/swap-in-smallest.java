class Solution {
    public String sortLetters(String s) {
        char[] chars = s.toCharArray();
        for (int i = 0; i < chars.length; i++) {
            if (isLetter(chars[i])) {
                // Find the smallest letter from here on. Uppercase letters have smaller codes.
                int smallest = i;
                for (int j = i + 1; j < chars.length; j++) {
                    if (isLetter(chars[j]) && chars[j] < chars[smallest]) smallest = j;
                }
                char out = chars[i];
                chars[i] = chars[smallest];
                chars[smallest] = out;
            }
        }
        return new String(chars);
    }

    private boolean isLetter(char c) {
        return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    }
}
