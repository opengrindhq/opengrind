import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    private long pow10i(int e) {
        long p = 1;
        for (int i = 0; i < e; i++) p *= 10;
        return p;
    }

    private long reverseDigits(long x) {
        long r = 0;
        while (x > 0) {
            r = r * 10 + x % 10;
            x /= 10;
        }
        return r;
    }

    // The last digit comes out first.
    private List<Integer> digitsBackwards(long x, int base) {
        List<Integer> digits = new ArrayList<>();
        while (x > 0) {
            digits.add((int) (x % base));
            x /= base;
        }
        return digits;
    }

    public long kMirror(int k, int n) {
        long total = 0;
        int found = 0;
        for (int length = 1;; length++) {
            // A base 10 palindrome is set by its first half; an odd length uses the middle digit once.
            int halfLen = (length + 1) / 2;
            long low = pow10i(halfLen - 1), high = pow10i(halfLen);
            for (long half = low; half < high; half++) {
                long pal = (length % 2 == 1) ? half * pow10i(halfLen - 1) + reverseDigits(half / 10)
                                             : half * pow10i(halfLen) + reverseDigits(half);
                List<Integer> backwards = digitsBackwards(pal, k);
                List<Integer> forwards = new ArrayList<>(backwards);
                Collections.reverse(forwards);
                if (forwards.equals(backwards)) {
                    total += pal;
                    if (++found == n) return total;
                }
            }
        }
    }
}
