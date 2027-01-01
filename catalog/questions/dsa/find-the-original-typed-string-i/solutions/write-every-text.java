import java.util.ArrayList;
import java.util.List;

class Solution {
    public int possibleStringCount(String word) {
        List<String> texts = new ArrayList<>();
        texts.add(word); // no mistake at all
        int start = 0;
        while (start < word.length()) {
            int end = start;
            while (end < word.length() && word.charAt(end) == word.charAt(start)) end++;
            String run = word.substring(start, end);
            int shorter = run.length() - 1; // at least one letter of the run was meant
            for (int cut = 1; cut <= shorter; cut++) {
                texts.add(word.substring(0, start) + word.substring(start + cut));
            }
            start = end;
        }
        return texts.size();
    }
}
