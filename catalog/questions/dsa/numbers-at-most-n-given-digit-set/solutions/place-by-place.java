class Solution {
    public int atMostNGivenDigitSet(String[] digits, int n) {
        String s = Integer.toString(n);
        int len = s.length();
        int m = digits.length;
        // Every number with fewer digits than n is free to use any digit at every place.
        long shorter = 0;
        for (int length = 1; length < len; length++) {
            shorter += power(m, length);
        }
        long total = shorter;
        for (int i = 0; i < len; i++) {
            // Every place before this one matches n. A smaller digit here leaves every later place free.
            char ch = s.charAt(i);
            long smaller = 0;
            boolean found = false;
            for (String d : digits) {
                char c = d.charAt(0);
                if (c < ch) smaller++;
                if (c == ch) found = true;
            }
            long free = power(m, len - i - 1);
            long added = smaller * free;
            total += added;
            if (!found) return (int) total;
        }
        // Every digit of n is in the list, so n itself can be written.
        total += 1;
        return (int) total;
    }

    private long power(long base, int exp) {
        long result = 1;
        for (int j = 0; j < exp; j++) result *= base;
        return result;
    }
}
