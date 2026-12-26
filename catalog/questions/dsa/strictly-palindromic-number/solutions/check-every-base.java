import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public boolean isStrictlyPalindromic(int n) {
        for (int base = 2; base < n - 1; base++) {
            // The remainders are the digits of n in this base, last digit first.
            List<Integer> digits = new ArrayList<>();
            int m = n;
            while (m > 0) {
                int digit = m % base;
                digits.add(digit);
                m /= base;
            }
            List<Integer> written = new ArrayList<>(digits);
            Collections.reverse(written);
            if (!digits.equals(written)) return false;
        }
        return true;
    }
}
