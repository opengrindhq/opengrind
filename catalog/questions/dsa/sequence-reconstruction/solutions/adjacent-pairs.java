class Solution {
    public boolean sequenceReconstruction(int[] nums, int[][] sequences) {
        int n = nums.length;
        boolean[] seen = new boolean[n + 1];
        Set<Integer> pairs = new HashSet<>();  // every two neighbours inside a list, stored as first * (n + 1) + second
        for (int[] seq : sequences) {
            for (int j = 0; j < seq.length; j++) {
                seen[seq[j]] = true;
                if (j > 0) pairs.add(seq[j - 1] * (n + 1) + seq[j]);
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int value = 1; value <= n; value++) {
            if (!seen[value]) return false;
        }
        for (int i = 0; i + 1 < n; i++) {
            int pair = nums[i] * (n + 1) + nums[i + 1];
            // If it is in no list, no list holds both values, and the two could swap places.
            if (!pairs.contains(pair)) return false;
        }
        return true;
    }
}
