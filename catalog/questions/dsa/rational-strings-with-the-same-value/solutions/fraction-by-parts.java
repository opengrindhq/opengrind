class Solution {
    public boolean isRationalEqual(String s, String t) {
        return Arrays.equals(valueOf(s), valueOf(t));
    }

    private static long[] valueOf(String text) {
        String head = text, repeating = "";
        int open = text.indexOf('(');
        if (open >= 0) {
            head = text.substring(0, open);
            repeating = text.substring(open + 1, text.length() - 1);
        }
        String whole = head, digits = "";
        int dot = head.indexOf('.');
        if (dot >= 0) {
            whole = head.substring(0, dot);
            digits = head.substring(dot + 1);
        }
        int a = digits.length(), b = repeating.length();
        long head10 = Long.parseLong(whole + digits);
        long num, den;
        if (b == 0) {
            num = head10;
            den = pow10(a);
        } else {
            long nines = pow10(b) - 1;
            den = pow10(a) * nines;
            num = head10 * nines + Long.parseLong(repeating);
        }
        long g = gcd(num, den);
        return new long[] {num / g, den / g};
    }

    private static long pow10(int e) {
        long p = 1;
        for (int i = 0; i < e; i++) {
            p *= 10;
        }
        return p;
    }

    private static long gcd(long a, long b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
