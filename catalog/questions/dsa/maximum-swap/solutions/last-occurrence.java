class Solution {
    public int maximumSwap(int num) {
        char[] digits = Integer.toString(num).toCharArray();
        int[] last = new int[10];  // last[d] is the last position of digit d, or -1
        Arrays.fill(last, -1);
        for (int i = 0; i < digits.length; i++) {
            int d = digits[i] - '0';
            last[d] = i;  // a later copy replaces an earlier one
        }
        for (int i = 0; i < digits.length; i++) {
            int d = digits[i] - '0';
            // Try the biggest digit first. Its last copy is the one that moves.
            for (int bigger = 9; bigger > d; bigger--) {
                int j = last[bigger];
                if (j > i) {
                    char tmp = digits[i];
                    digits[i] = digits[j];
                    digits[j] = tmp;
                    return Integer.parseInt(new String(digits));
                }
            }
        }
        return num;
    }
}
