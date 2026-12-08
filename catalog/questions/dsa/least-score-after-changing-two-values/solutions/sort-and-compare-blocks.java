class Solution {
    public int leastScore(int[] values) {
        int[] ordered = values.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        return Math.min(ordered[n - 3] - ordered[0], Math.min(ordered[n - 2] - ordered[1], ordered[n - 1] - ordered[2]));
    }
}
