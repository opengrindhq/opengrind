class Solution {
    public int[] getNoZeroIntegers(int n) {
        for (int a = 1; a < n; a++) {
            int b = n - a;
            String aDigits = String.valueOf(a);
            String bDigits = String.valueOf(b);
            if (zeroFree(aDigits) && zeroFree(bDigits)) return new int[]{a, b};
        }
        // Never reached: every n from 2 up has a zero-free split.
        return new int[]{0, 0};
    }

    private boolean zeroFree(String digits) {
        return digits.indexOf('0') < 0;
    }
}
