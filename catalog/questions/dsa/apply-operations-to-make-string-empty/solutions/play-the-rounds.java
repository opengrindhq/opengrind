import java.util.ArrayList;
import java.util.List;

class Solution {
    // Plays each round as the statement says and stops when a round would empty the string.
    // A deleted letter leaves a '.' in its slot, so every other letter keeps its place.
    public String lastNonEmptyString(String s) {
        String left = s;
        while (true) {
            List<Integer> dropped = new ArrayList<>();
            for (char letter = 'a'; letter <= 'z'; letter++) {
                int at = left.indexOf(letter);
                if (at >= 0) dropped.add(at);
            }

            StringBuilder after = new StringBuilder(left);
            for (int at : dropped) after.setCharAt(at, '.');
            boolean empty = after.chars().allMatch(ch -> ch == '.');
            if (empty) return left.replace(".", "");
            left = after.toString();
        }
    }
}
