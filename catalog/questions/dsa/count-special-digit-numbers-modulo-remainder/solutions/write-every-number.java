class Solution {
    // The digits position k may take, counting positions from 1.
    private int[] digitsAt(int k) {
        if (k == 1) return new int[]{1, 4, 6, 8, 9};
        for (int i = 2; i < k; i++)
            if (k % i == 0) return new int[]{0, 1, 4, 6, 8, 9};
        return new int[]{2, 3, 5, 7};
    }

    public int countSpecialDigitNumbers(int d, int e, int f) {
        final int MOD = 1000000007;
        // Write every allowed prefix of d - 1 digits. Before any digit there is one, the empty prefix.
        List<Long> prefixes = new ArrayList<>();
        prefixes.add(0L);
        for (int k = 1; k < d; k++) {
            List<Long> longer = new ArrayList<>();
            for (long prefix : prefixes)
                for (int digit : digitsAt(k)) longer.add(prefix * 10 + digit);
            prefixes = longer;
        }
        // Finish each prefix with every digit the last position may take.
        int[] lastDigits = digitsAt(d);
        List<Integer> remainders = new ArrayList<>();
        int count = 0;
        for (long prefix : prefixes) {
            for (int digit : lastDigits) {
                long number = prefix * 10 + digit;
                remainders.add((int) (number % e));
                if (number % e == f) count++;
            }
        }
        return count % MOD;
    }
}
