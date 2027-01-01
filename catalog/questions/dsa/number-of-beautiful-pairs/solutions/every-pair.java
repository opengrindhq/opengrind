class Solution {
    public int countBeautifulPairs(int[] nums) {
        int total = 0;
        for (int i = 0; i < nums.length - 1; i++) {
            int leading = nums[i];
            while (leading >= 10) leading /= 10;
            for (int j = i + 1; j < nums.length; j++) {
                int last = nums[j] % 10;
                int shared = gcd(leading, last);
                if (shared == 1) total++;
            }
        }
        return total;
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
