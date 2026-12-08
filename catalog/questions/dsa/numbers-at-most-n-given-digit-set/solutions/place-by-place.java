class Solution {
    public int atMostNGivenDigitSet(String[] digits, int n) {
        String s = Integer.toString(n);
        int len = s.length();
        long m = digits.length;
        long total = 0;
        for (int length = 1; length < len; length++) {
            total += power(m, length);
        }
        for (int i = 0; i < len; i++) {
            char ch = s.charAt(i);
            long smaller = 0;
            boolean found = false;
            for (String d : digits) {
                char c = d.charAt(0);
                if (c < ch) smaller++;
                if (c == ch) found = true;
            }
            total += smaller * power(m, len - i - 1);
            if (!found) return (int) total;
        }
        return (int) total + 1;
    }

    private long power(long base, int exp) {
        long result = 1;
        for (int j = 0; j < exp; j++) result *= base;
        return result;
    }
}
