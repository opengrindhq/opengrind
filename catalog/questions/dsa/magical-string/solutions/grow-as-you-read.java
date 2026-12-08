class Solution {
    public int magicalString(int n) {
        int[] digits = new int[Math.max(n, 3) + 2];
        digits[0] = 1;
        digits[1] = 2;
        digits[2] = 2;
        int length = 3, reader = 2, nextDigit = 1;
        while (length < n) {
            int copies = digits[reader];
            for (int k = 0; k < copies; k++) digits[length++] = nextDigit;
            nextDigit = 3 - nextDigit;
            reader++;
        }
        int ones = 0;
        for (int k = 0; k < n; k++) {
            if (digits[k] == 1) ones++;
        }
        return ones;
    }
}
