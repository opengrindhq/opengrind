import java.util.Map;

class Solution {
    public int romanToInt(String s) {
        Map<Character, Integer> values = Map.of(
            'I', 1, 'V', 5, 'X', 10, 'L', 50, 'C', 100, 'D', 500, 'M', 1000);
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            char letter = s.charAt(i);
            int value = values.get(letter);
            int after = i + 1 < s.length() ? values.get(s.charAt(i + 1)) : 0; // nothing follows the last letter
            int change = value < after ? -value : value;
            total += change;
        }
        return total;
    }
}
