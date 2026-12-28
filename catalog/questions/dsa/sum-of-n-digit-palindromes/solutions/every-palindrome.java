class Solution {
    public String sumPalindromes(int n) {
        int halfLength = (n + 1) / 2;
        int first = 1;
        for (int k = 1; k < halfLength; k++) first *= 10;
        int last = first * 10 - 1;
        if (n == 1) first = 0;
        long total = 0;
        for (int half = first; half <= last; half++) {
            String left = String.valueOf(half);
            // An odd length has one middle digit, already in left.
            String right = new StringBuilder(left).reverse().substring(n % 2);
            long number = Long.parseLong(left + right);
            total += number;
        }
        return String.valueOf(total);
    }
}
