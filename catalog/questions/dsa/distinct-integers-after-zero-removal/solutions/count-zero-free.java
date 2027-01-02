class Solution {
    public long distinctAfterZeroRemoval(long n) {
        String digits = Long.toString(n);
        int places = digits.length();
        // Numbers shorter than n are all below it, so each place can hold any of 1 to 9.
        long shorter = 0;
        for (int length = 1; length < places; length++) shorter += power9(length);
        long total = shorter;
        for (int i = 0; i < places; i++) {
            // Every place before this one matches n.
            int digit = digits.charAt(i) - '0';
            // No zero-free number can match n here, and any digit from 1 up is too big.
            if (digit == 0) return total;
            int smaller = digit - 1;
            long free = power9(places - i - 1);
            long added = smaller * free;
            total += added;
        }
        // n has no zero, so n itself counts.
        total += 1;
        return total;
    }

    private long power9(int exponent) {
        long power = 1;
        for (int j = 0; j < exponent; j++) power *= 9;
        return power;
    }
}
