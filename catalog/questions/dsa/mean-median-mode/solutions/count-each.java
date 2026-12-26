class Solution {
    public int[] meanMedianMode(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) total += x;
        int[] s = nums.clone();
        Arrays.sort(s);
        long g = gcd(total, n);
        long medP, medQ;
        if (n % 2 == 1) {
            medP = s[n / 2];
            medQ = 1;
        } else {
            long pair = (long) s[n / 2 - 1] + s[n / 2];
            long h = gcd(pair, 2);
            medP = pair / h;
            medQ = 2 / h;
        }
        int bestMode = s[0];
        int bestCount = 0;
        // Brute force: count each different value by reading the whole list.
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int x : nums) distinct.add(x);
        for (int x : distinct) {
            int count = 0;
            for (int y : nums) {
                if (y == x) count++;
            }
            if (count > bestCount) {
                bestCount = count;
                bestMode = x;
            }
        }
        return new int[]{(int) (total / g), (int) (n / g), (int) medP, (int) medQ, bestMode};
    }

    private static long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
