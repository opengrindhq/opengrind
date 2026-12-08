class Solution {
    public int numFriendRequests(int[] ages) {
        long[] count = new long[121];
        for (int age : ages) count[age]++;
        long total = 0;
        for (int x = 1; x <= 120; x++) {
            if (count[x] == 0) continue;
            for (int y = 1; y <= x; y++) {
                // Half of x plus seven, doubled to stay in whole numbers.
                if (2 * y <= x + 14 || (y > 100 && x < 100)) continue;
                long sameAge = (y == x) ? 1 : 0;  // a person never asks themselves
                total += count[x] * (count[y] - sameAge);
            }
        }
        return (int) total;
    }
}
