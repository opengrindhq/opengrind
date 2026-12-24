class Solution {
    public int maximumSwap(int num) {
        char[] digits = Integer.toString(num).toCharArray();
        int best = num;
        for (int i = 0; i < digits.length; i++) {
            for (int j = i + 1; j < digits.length; j++) {
                swap(digits, i, j);
                int made = Integer.parseInt(new String(digits));
                best = Math.max(best, made);
                swap(digits, i, j);  // put them back for the next pair
            }
        }
        return best;
    }

    private void swap(char[] digits, int i, int j) {
        char tmp = digits[i];
        digits[i] = digits[j];
        digits[j] = tmp;
    }
}
