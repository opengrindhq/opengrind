class Solution {
    public int largestPerimeter(int[] nums) {
        int best = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int[] three = {nums[i], nums[j], nums[k]};
                    Arrays.sort(three);
                    int shortest = three[0], mid = three[1], longest = three[2];
                    int total = shortest + mid;
                    if (total > longest) {
                        int perimeter = total + longest;
                        best = Math.max(best, perimeter);
                    }
                }
            }
        }
        return best;
    }
}
