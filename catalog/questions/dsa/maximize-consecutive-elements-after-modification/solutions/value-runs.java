class Solution {
    public int maxSelectedElements(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        // best[v] is the longest run of picked final values that ends exactly at v.
        int[] best = new int[sorted[sorted.length - 1] + 2];
        for (int value : sorted) {
            int keep = 1 + best[value - 1];
            int bump = 1 + best[value];
            best[value] = Math.max(best[value], keep);
            best[value + 1] = Math.max(best[value + 1], bump);
        }
        int answer = 0;
        for (int run : best) {
            answer = Math.max(answer, run);
        }
        return answer;
    }
}
