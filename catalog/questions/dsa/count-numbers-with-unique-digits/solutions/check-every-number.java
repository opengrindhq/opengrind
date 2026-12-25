import java.util.*;

class Solution {
    public int countNumbersWithUniqueDigits(int n) {
        int limit = 1;
        for (int i = 0; i < n; i++) limit *= 10;
        int count = 0;
        for (int x = 0; x < limit; x++) {
            String digits = Integer.toString(x);
            Set<Character> seen = new HashSet<>();
            for (char digit : digits.toCharArray()) seen.add(digit);
            if (seen.size() == digits.length()) {
                count++;
            }
        }
        return count;
    }
}
