class Solution {
    public int maxDistance(int[] position, int m) {
        int[] spots = position.clone();
        Arrays.sort(spots);
        int lo = 1, hi = spots[spots.length - 1] - spots[0];
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            int count = 1, last = spots[0];
            for (int i = 1; i < spots.length && count < m; i++) {
                if (spots[i] - last >= mid) {
                    count++;
                    last = spots[i];
                }
            }
            if (count >= m) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
