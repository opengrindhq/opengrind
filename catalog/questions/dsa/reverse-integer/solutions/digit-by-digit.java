class Solution {
    public int reverse(int x) {
        long rest = Math.abs((long) x);
        long flipped = 0;
        while (rest > 0) {
            long digit = rest % 10;
            flipped = flipped * 10 + digit;
            rest /= 10;
        }
        long result = x < 0 ? -flipped : flipped;
        if (result < Integer.MIN_VALUE || result > Integer.MAX_VALUE) {
            return 0;
        }
        return (int) result;
    }
}
