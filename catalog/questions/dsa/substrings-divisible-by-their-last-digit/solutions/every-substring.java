import java.util.ArrayList;
import java.util.List;

class Solution {
    public long countSubstrings(String s) {
        long total = 0;
        for (int end = 0; end < s.length(); end++) {
            int d = s.charAt(end) - '0';
            List<Integer> remainders = new ArrayList<>();  // one for every substring that ends here, the shortest first
            if (d != 0) {
                int remainder = 0;
                int place = 1;  // what the digit at start is worth: 1, 10, 100, ... modulo d
                for (int start = end; start >= 0; start--) {
                    remainder = (remainder + (s.charAt(start) - '0') * place) % d;
                    place = place * 10 % d;
                    remainders.add(remainder);
                }
            }
            long starts = remainders.stream().filter(r -> r == 0).count();
            total += starts;
        }
        return total;
    }
}
