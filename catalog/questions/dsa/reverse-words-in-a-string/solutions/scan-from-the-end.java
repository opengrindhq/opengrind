import java.util.ArrayList;
import java.util.List;

class Solution {
    public String reverseWords(String s) {
        List<String> words = new ArrayList<>();
        int i = s.length() - 1;
        while (i >= 0) {
            if (s.charAt(i) == ' ') {
                i--;
                continue;
            }
            int j = i;
            while (j >= 0 && s.charAt(j) != ' ') {
                j--;
            }
            int start = j + 1;  // j stopped on the space before the word, or at -1
            String word = s.substring(start, i + 1);
            words.add(word);
            i = j;
        }
        return String.join(" ", words);
    }
}
