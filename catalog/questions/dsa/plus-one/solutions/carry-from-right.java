class Solution {
    public int[] plusOne(int[] digits) {
        int[] result = digits.clone();
        for (int i = result.length - 1; i >= 0; i--) {
            int digit = result[i];
            int total = digit + 1;
            if (digit < 9) {
                result[i] = total;
                return result;
            }
            result[i] = 0; // total is 10: write 0 and add one to the digit on the left
        }
        // Every digit was 9: a 1 in front, and Java fills the rest with zeros.
        int[] longer = new int[digits.length + 1];
        longer[0] = 1;
        return longer;
    }
}
