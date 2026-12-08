class Solution {
    public int threeSumMulti(int[] arr, int target) {
        long[] count = new long[101];
        for (int x : arr) count[x]++;
        long total = 0;
        for (int a = 0; a <= 100; a++) {
            for (int b = a; b <= 100; b++) {
                int c = target - a - b;
                if (c < b || c > 100) continue;
                long ways;
                if (a == b && b == c) ways = count[a] * (count[a] - 1) * (count[a] - 2) / 6;
                else if (a == b) ways = count[a] * (count[a] - 1) / 2 * count[c];
                else if (b == c) ways = count[a] * (count[b] * (count[b] - 1) / 2);
                else ways = count[a] * count[b] * count[c];
                total += ways;
            }
        }
        return (int) (total % 1000000007L);
    }
}
