class Solution {
    public int[] longestObstacleCourseAtEachPosition(int[] obstacles) {
        int n = obstacles.length;
        // length[i]: the longest course that ends at position i.
        int[] length = new int[n];
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int j = 0; j < i; j++) {
                // Only an obstacle that is no taller can come just before this one.
                if (obstacles[j] <= obstacles[i]) {
                    best = Math.max(best, length[j]);
                }
            }
            length[i] = best + 1;
        }
        return length;
    }
}
