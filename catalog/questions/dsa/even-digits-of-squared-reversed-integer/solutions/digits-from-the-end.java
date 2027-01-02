class Solution {
    public String reverseSquareEvenDigits(int n) {
        long back = 0;
        int rest = n;
        while (rest > 0) {
            int taken = rest % 10;
            back = back * 10 + taken;
            rest /= 10;
        }
        long square = back * back;
        if (square == 0) return "0"; // the loop below would find no digits in 0
        String kept = "";
        long left = square;
        while (left > 0) {
            long digit = left % 10;
            if (digit % 2 == 0) {
                // The digits come out last first, so each one goes in front.
                kept = kept.isEmpty() ? Long.toString(digit) : digit + " " + kept;
            }
            left /= 10;
        }
        return kept;
    }
}
