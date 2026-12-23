import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public boolean checkValidString(String s) {
        int stars = 0;
        for (char ch : s.toCharArray()) {
            if (ch == '*') {
                stars++;
            }
        }
        char[] picks = new char[stars];  // picks[k] is how the k-th star is read; a space is nothing
        Arrays.fill(picks, '(');
        while (true) {
            int k = 0;
            int depth = 0;
            List<Integer> depths = new ArrayList<>();  // how many brackets are open after each character
            boolean balanced = true;
            for (char ch : s.toCharArray()) {
                if (ch == '*') {
                    ch = picks[k];
                    k++;
                }
                if (ch == '(') {
                    depth++;
                } else if (ch == ')') {
                    depth--;
                }
                depths.add(depth);
                if (depth < 0) {  // a close bracket with nothing to close
                    balanced = false;
                    break;
                }
            }
            if (balanced && depth == 0) {
                return true;
            }
            // The next combination: change the last star that has a reading left, and restart those after it.
            int last = stars - 1;
            while (last >= 0 && picks[last] == ' ') {
                picks[last] = '(';
                last--;
            }
            if (last < 0) {
                return false;
            }
            picks[last] = picks[last] == '(' ? ')' : ' ';
        }
    }
}
