class Solution {
    public int maxDistToClosest(int[] seats) {
        int n = seats.length;
        int first = -1;
        int last = -1;
        int best = 0;
        for (int i = 0; i < n; i++) {
            if (seats[i] == 1) {
                if (first < 0) {
                    first = i;
                } else {
                    best = Math.max(best, (i - last) / 2);
                }
                last = i;
            }
        }
        return Math.max(best, Math.max(first, n - 1 - last));
    }
}
