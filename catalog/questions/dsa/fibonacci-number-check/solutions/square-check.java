class Solution {
    public boolean isFibonacci(int n) {
        long fives = 5L * n * n;
        boolean plus = isSquare(fives + 4);
        boolean minus = isSquare(fives - 4);
        return plus || minus;
    }

    private boolean isSquare(long value) {
        if (value < 0) return false;
        long root = (long) Math.sqrt((double) value);
        while (root * root > value) root--;  // put right any rounding
        while ((root + 1) * (root + 1) <= value) root++;
        long square = root * root;
        return square == value;
    }
}
