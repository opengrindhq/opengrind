class Solution {
    public int splitNum(int num) {
        char[] digits = String.valueOf(num).toCharArray();
        Arrays.sort(digits);
        StringBuilder first = new StringBuilder();
        StringBuilder second = new StringBuilder();
        for (int i = 0; i < digits.length; i++) {
            // Deal the sorted digits out in turn.
            if (i % 2 == 0) {
                first.append(digits[i]);
            } else {
                second.append(digits[i]);
            }
        }
        return Integer.parseInt(first.toString()) + Integer.parseInt(second.toString());
    }
}
