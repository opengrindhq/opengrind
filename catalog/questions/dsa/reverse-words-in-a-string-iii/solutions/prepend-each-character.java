import java.util.ArrayList;
import java.util.List;

class Solution {
    public String reverseWords(String s) {
        List<String> words = new ArrayList<>();
        for (String word : s.split(" ")) {
            String reversedWord = "";
            for (char ch : word.toCharArray()) {
                reversedWord = ch + reversedWord;
            }
            words.add(reversedWord);
        }
        return String.join(" ", words);
    }
}
