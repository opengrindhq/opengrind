class Solution {
    static final long MOD = 1000000007L;

    public int sumOfPower(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long total = 0;
        for (int i = 0; i < values.length; i++) {
            long top = values[i];
            long square = top * top % MOD;
            long added = square * top % MOD;  // the group of this hero alone
            total = (total + added) % MOD;
            for (int j = 0; j < i; j++) {
                long weakest = values[j];
                int between = i - j - 1;
                long ways = powerOfTwo(between);  // each hero between them is in or out
                added = square * weakest % MOD * ways % MOD;
                total = (total + added) % MOD;
            }
        }
        return (int) total;
    }

    private long powerOfTwo(int exponent) {
        long result = 1, base = 2;
        for (; exponent > 0; exponent /= 2) {
            if (exponent % 2 == 1) result = result * base % MOD;
            base = base * base % MOD;
        }
        return result;
    }
}
