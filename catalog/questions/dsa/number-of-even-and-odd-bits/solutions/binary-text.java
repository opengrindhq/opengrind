class Solution {
    public int[] evenOddBit(int n) {
        String digits = Integer.toBinaryString(n);
        int even = 0, odd = 0;
        for (int index = 0; index < digits.length(); index++) {
            int position = digits.length() - 1 - index;
            if (digits.charAt(index) == '1') {
                if (position % 2 == 0) even++;
                else odd++;
            }
        }
        return new int[] {even, odd};
    }
}
