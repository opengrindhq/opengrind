class Solution {
    public boolean isRationalEqual(String s, String t) {
        return Arrays.equals(toFraction(s), toFraction(t));
    }

    private static long[] toFraction(String text) {
        String plain = text, repeating = "";
        int open = text.indexOf('(');
        if (open >= 0) {
            plain = text.substring(0, open);
            repeating = text.substring(open + 1, text.length() - 1);
        }
        String whole = plain, digits = "";
        int dot = plain.indexOf('.');
        if (dot >= 0) {
            whole = plain.substring(0, dot);
            digits = plain.substring(dot + 1);
        }
        int a = digits.length(), b = repeating.length();
        // shift copies of the number have the dot right before the block, and head before the dot.
        long shift = powerOfTen(a);
        long head = Long.parseLong(whole + digits);
        long num, den;
        if (b == 0) {
            num = head;
            den = shift;
        } else {
            // The block alone is worth block / nines, with one nine for each of its digits.
            long block = Long.parseLong(repeating);
            long nines = powerOfTen(b) - 1;
            den = shift * nines;
            num = head * nines + block;
        }
        long g = gcd(num, den);
        long lowDen = den / g;
        long lowNum = num / g;
        return new long[] {lowNum, lowDen};
    }

    private static long powerOfTen(int e) {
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
