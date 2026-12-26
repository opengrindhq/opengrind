class Solution {
    public int minimizeXor(int num1, int num2) {
        int target = Integer.bitCount(num2);
        int x = num1;
        int current = Integer.bitCount(x);

        while (current > target) {
            // Clear the lowest set bit
            x &= x - 1;
            current--;
        }

        while (current < target) {
            // Set the lowest position where x has a 0
            for (int i = 0; i < 32; i++) {
                if ((x & (1 << i)) == 0) {
                    x |= (1 << i);
                    current++;
                    break;
                }
            }
        }

        return x;
    }
}
