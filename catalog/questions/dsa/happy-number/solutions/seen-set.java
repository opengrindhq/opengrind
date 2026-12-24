import java.util.*;

class Solution {
    public boolean isHappy(int n) {
        Set<Integer> seen = new HashSet<>();
        while (n != 1 && !seen.contains(n)) {
            seen.add(n);
            int value = n;
            List<Integer> squares = new ArrayList<>();
            for (char d : String.valueOf(value).toCharArray()) squares.add((d - '0') * (d - '0'));
            n = 0;
            for (int square : squares) n += square;
        }
        return n == 1;
    }
}
