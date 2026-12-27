import java.util.*;

class Solution {
    public int numDupDigitsAtMostN(int n) {
        int repeats = 0;
        for (int number = 1; number <= n; number++) {
            String digits = Integer.toString(number);
            Set<Character> seen = new HashSet<>();
            for (char digit : digits.toCharArray()) seen.add(digit);
            if (seen.size() < digits.length()) {
                repeats++;
                int repeat = number;  // a digit is there twice: this number counts
            }
        }
        return repeats;
    }
}
