import java.util.ArrayList;
import java.util.Arrays;
import java.util.Comparator;
import java.util.List;

class Solution {
    public String sortSentence(String s) {
        String[] words = s.split(" ");
        String[] ordered = words.clone();
        Arrays.sort(ordered, Comparator.comparing((String word) -> word.charAt(word.length() - 1)));
        List<String> answer = new ArrayList<>();
        for (int i = 0; i < ordered.length; i++) {
            String word = ordered[i];
            String letters = word.substring(0, word.length() - 1);
            answer.add(letters);
        }
        return String.join(" ", answer);
    }
}
