import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean areNumbersAscending(String s) {
        String[] tokens = s.split(" ");
        List<Integer> numbers = new ArrayList<>();
        for (String token : tokens) {
            if (Character.isDigit(token.charAt(0))) {
                numbers.add(Integer.parseInt(token));
            }
        }
        for (int i = 1; i < numbers.size(); i++) {
            int value = numbers.get(i);
            int before = numbers.get(i - 1);
            if (value <= before) return false;
        }
        return true;
    }
}
