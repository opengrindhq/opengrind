class Solution {
    public int[] evenOddBit(int n) {
        int even = 0, odd = 0;
        for (int position = 0; n > 0; position++, n >>= 1) {
            int bit = n & 1;
            if (bit == 1) {
                if (position % 2 == 0) even++;
                else odd++;
            }
        }
        return new int[] {even, odd};
    }
}
