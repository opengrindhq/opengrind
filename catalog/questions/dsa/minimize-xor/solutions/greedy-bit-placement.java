class Solution {
    public int minimizeXor(int num1, int num2) {
        int target = Integer.bitCount(num2);
        int x = 0;

        // Pass one: match the set bits of num1, highest first
        for (int i = 31; i >= 0; i--) {
            if (target > 0 && ((num1 & (1 << i)) != 0)) {
                x |= (1 << i);
                target--;
            }
        }

        // Pass two: put the extra set bits in the lowest positions where x has a 0
        for (int i = 0; i < 32; i++) {
            if (target > 0 && ((x & (1 << i)) == 0)) {
                x |= (1 << i);
                target--;
            }
        }

        return x;
    }
}
