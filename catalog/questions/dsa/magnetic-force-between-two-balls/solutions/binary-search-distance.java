class Solution {
    public int maxDistance(int[] position, int m) {
        int[] spots = position.clone();
        Arrays.sort(spots);
        int low = 1, high = spots[spots.length - 1] - spots[0];
        while (low < high) {
            int mid = low + (high - low + 1) / 2;  // round up, so moving low onto mid always shrinks the range
            List<Integer> balls = new ArrayList<>();
            balls.add(spots[0]);
            for (int i = 1; i < spots.length && balls.size() < m; i++) {
                int apart = spots[i] - balls.get(balls.size() - 1);
                if (apart >= mid) balls.add(spots[i]);
            }
            if (balls.size() == m) low = mid;  // mid fits, so every narrower gap does too
            else high = mid - 1;               // mid is too wide, so every wider gap is too
        }
        return low;
    }
}
