class Solution {
    public int countBeautifulPairs(int[] nums) {
        int[] leadingCounts = new int[10];
        int total = 0;
        for (int x : nums) {
            int last = x % 10;
            int added = 0;
            for (int lead = 1; lead <= 9; lead++) {
                if (leadingCounts[lead] > 0 && gcd(lead, last) == 1) {
                    added += leadingCounts[lead];
                }
            }
            total += added;
            int leading = x;
            while (leading >= 10) leading /= 10;
            leadingCounts[leading]++;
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
