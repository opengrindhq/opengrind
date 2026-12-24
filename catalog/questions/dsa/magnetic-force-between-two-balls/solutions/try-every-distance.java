class Solution {
    public int maxDistance(int[] position, int m) {
        int[] spots = position.clone();
        Arrays.sort(spots);
        int best = 1;
        for (int gap = 1; gap <= spots[spots.length - 1] - spots[0]; gap++) {
            List<Integer> balls = new ArrayList<>();
            balls.add(spots[0]);
            for (int i = 1; i < spots.length; i++) {
                int apart = spots[i] - balls.get(balls.size() - 1);
                if (apart >= gap) balls.add(spots[i]);
            }
            if (balls.size() >= m) best = gap;  // wider than every gap that fit before it
        }
        return best;
    }
}
