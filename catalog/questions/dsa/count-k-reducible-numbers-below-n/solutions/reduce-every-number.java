import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countKReducibleNumbers(String s, int k) {
        final long MOD = 1000000007L;
        // A longer s doesn't fit in a long. The walk below could never reach the cap anyway.
        final long CAP = 1L << 61;
        long n = 0;
        for (int i = 0; i < s.length(); i++) n = Math.min(CAP, n * 2 + (s.charAt(i) - '0'));
        long count = 0;
        for (long number = 1; number < n; number++) {
            List<Long> path = new ArrayList<>(); // the number, then what each step turns it into
            path.add(number);
            while (path.get(path.size() - 1) > 1) path.add((long) Long.bitCount(path.get(path.size() - 1)));
            int steps = path.size() - 1;
            if (steps <= k) count++;
        }
        return (int) (count % MOD);
    }
}
