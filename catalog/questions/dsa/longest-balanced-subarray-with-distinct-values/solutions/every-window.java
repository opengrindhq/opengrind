class Solution {
    public int longestBalanced(int[][] nums) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int[] counts = new int[3];
            Set<Integer> seen = new HashSet<>();
            int longest = 0;
            int stop = start;
            while (stop < nums.length && !seen.contains(nums[stop][1])) {
                int cat = nums[stop][0], val = nums[stop][1];
                seen.add(val);
                counts[cat]++;
                stop++;
                if (counts[0] == counts[1] && counts[1] == counts[2]) longest = stop - start;
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
