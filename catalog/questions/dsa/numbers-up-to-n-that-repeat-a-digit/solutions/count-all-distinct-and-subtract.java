class Solution {
    public int numDupDigitsAtMostN(int n) {
        String digits = Integer.toString(n);
        int length = digits.length();
        // Shorter numbers: the first digit has 9 choices, then the rest come from the other 9 digits.
        long shorter = 0;
        for (int size = 1; size < length; size++) {
            shorter += 9 * perm(9, size - 1);
        }
        long unique = shorter;
        // Same length as n: keep the prefix that matches n, then pick a smaller digit at the next position.
        boolean[] used = new boolean[10];
        boolean complete = true;
        for (int i = 0; i < length; i++) {
            int digit = digits.charAt(i) - '0';
            int low = (i == 0) ? 1 : 0;
            int choices = 0;
            for (int c = low; c < digit; c++) {
                if (!used[c]) choices++;
            }
            long ways = perm(9 - i, length - i - 1); // to fill every place after this one
            long added = choices * ways;
            unique += added;
            if (used[digit]) {
                complete = false;
                break;
            }
            used[digit] = true;
        }
        if (complete) unique += 1; // n itself has all different digits
        int repeats = (int) (n - unique);
        return repeats;
    }

    // Ways to fill b slots from a distinct digits, in order.
    private long perm(int a, int b) {
        long result = 1;
        for (int t = 0; t < b; t++) result *= (a - t);
        return result;
    }
}
