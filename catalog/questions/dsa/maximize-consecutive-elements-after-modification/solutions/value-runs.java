class Solution {
    public int maxSelectedElements(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        // best[v] is the longest run of picked final values that ends exactly at v.
        int[] best = new int[ordered[ordered.length - 1] + 2];
        for (int value : ordered) {
            int raised = value + 1;
            // All three are read before anything is written, so this element is used only once.
            int below = best[value - 1];
            int here = best[value];
            int above = best[raised];
            int keep = 1 + below;
            int bump = 1 + here;
            best[value] = Math.max(here, keep);
            best[raised] = Math.max(above, bump);
        }
        int answer = 0;
        for (int run : best) {
            answer = Math.max(answer, run);
        }
        return answer;
    }
}
