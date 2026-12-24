import java.util.ArrayList;
import java.util.List;

class Solution {
    public int atMostNGivenDigitSet(String[] digits, int n) {
        // Build numbers one digit at a time. A number above n can't become a smaller one by adding digits, so drop it.
        int count = 0;
        List<String> frontier = new ArrayList<>(List.of(digits));
        while (!frontier.isEmpty()) {
            List<String> tested = frontier;
            List<String> passed = new ArrayList<>();
            for (String s : tested) {
                if (Long.parseLong(s) <= n) passed.add(s);
            }
            count += passed.size();
            frontier = new ArrayList<>();
            for (String s : passed) {
                for (String d : digits) frontier.add(s + d);
            }
        }
        return count;
    }
}
