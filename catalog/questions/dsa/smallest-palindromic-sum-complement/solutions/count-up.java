class Solution {
    public int minPalindromeGap(int x) {
        long limit = 1;  // the first number with one more bit than x
        while (limit <= x) limit *= 2;
        for (long total = (long) x + 1; total < limit; total++) {
            int y = (int) (total - x);
            String forwards = Long.toBinaryString(total);
            String backwards = new StringBuilder(forwards).reverse().toString();
            if (forwards.equals(backwards)) return y;
        }
        return -1;
    }
}
