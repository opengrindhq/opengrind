import java.util.Arrays;

class Solution {
    public int countBalancedPermutations(String num) {
        final int MOD = 1_000_000_007;
        char[] digits = num.toCharArray();
        Arrays.sort(digits);
        int found = 0;
        do {
            int evenSum = 0, oddSum = 0;
            for (int i = 0; i < digits.length; i++) {
                if (i % 2 == 0) evenSum += digits[i] - '0';
                else oddSum += digits[i] - '0';
            }
            if (evenSum == oddSum) found = (found + 1) % MOD;
        } while (nextArrangement(digits));
        return found;
    }

    // Moves to the next distinct arrangement in increasing order, or returns false after the last one.
    private static boolean nextArrangement(char[] digits) {
        int i = digits.length - 2;
        while (i >= 0 && digits[i] >= digits[i + 1]) i--;
        if (i < 0) return false;
        int j = digits.length - 1;
        while (digits[j] <= digits[i]) j--;
        swap(digits, i, j);
        for (int a = i + 1, b = digits.length - 1; a < b; a++, b--) swap(digits, a, b);
        return true;
    }

    private static void swap(char[] digits, int a, int b) {
        char kept = digits[a];
        digits[a] = digits[b];
        digits[b] = kept;
    }
}
