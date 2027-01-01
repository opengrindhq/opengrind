import java.util.HashMap;
import java.util.Map;

class Solution {
    public String keypadSequence(String sentence) {
        String[] keys = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        Map<Character, String> table = new HashMap<>();
        for (int k = 0; k < keys.length; k++) {
            String digit = String.valueOf(k + 2);
            for (int place = 0; place < keys[k].length(); place++) {
                char letter = keys[k].charAt(place);
                int presses = place + 1;
                table.put(letter, digit.repeat(presses));
            }
        }
        StringBuilder out = new StringBuilder();
        for (char ch : sentence.toCharArray()) {
            String typed = table.get(ch);
            out.append(typed);
        }
        return out.toString();
    }
}
