class Solution {
    public int minOperations(int[] values) {
        int g = 0;
        for (int v : values) g = gcd(g, v);
        if (g > 1) return 0;
        int oddCount = 0, oddBlocks = 0, length = 0;
        for (int v : values) {
            if (v % 2 != 0) {
                oddCount++;
                length++;
            } else {
                if (length % 2 == 1) oddBlocks++;
                length = 0;
            }
        }
        if (length % 2 == 1) oddBlocks++;
        return (oddCount + 3 * oddBlocks) / 2;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
