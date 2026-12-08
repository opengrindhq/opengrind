class Solution {
    public int minWalkingDistance(int[] positions, int k) {
        int[] ordered = positions.clone();
        Arrays.sort(ordered);
        int best = Integer.MAX_VALUE;
        for (int i = k - 1; i < ordered.length; i++) {
            best = Math.min(best, ordered[i] - ordered[i - k + 1]);
        }
        return best;
    }
}
