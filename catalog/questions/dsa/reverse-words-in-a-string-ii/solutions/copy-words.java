import java.util.*;

class Solution {
    public void reverseWords(char[] s) {
        // Not in place: the words are copied out, reversed, and copied back.
        List<String> words = Arrays.asList(new String(s).split(" "));
        Collections.reverse(words);
        int end = 0;
        for (String word : words) {
            if (end > 0) s[end++] = ' ';
            for (char letter : word.toCharArray()) s[end++] = letter;
        }
    }
}
