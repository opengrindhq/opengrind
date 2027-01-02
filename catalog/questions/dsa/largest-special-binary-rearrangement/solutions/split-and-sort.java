import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public String makeLargestSpecial(String s) {
        if (s.isEmpty()) return "";
        List<String> pieces = new ArrayList<>();
        int balance = 0;
        int start = 0;
        for (int i = 0; i < s.length(); i++) {
            balance += s.charAt(i) == '1' ? 1 : -1;
            if (balance == 0) {
                String piece = s.substring(start, i + 1);
                String inside = makeLargestSpecial(piece.substring(1, piece.length() - 1));
                pieces.add("1" + inside + "0");
                start = i + 1;
            }
        }
        List<String> ordered = new ArrayList<>(pieces);
        ordered.sort(Collections.reverseOrder());
        String result = String.join("", ordered);
        return result;
    }
}
