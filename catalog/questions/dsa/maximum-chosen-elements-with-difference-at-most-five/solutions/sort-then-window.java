class Solution {
    public int maxChosen(int[] heights) {
        int[] values = heights.clone();
        Arrays.sort(values);
        int best = 0, left = 0;
        for (int right = 0; right < values.length; right++) {
            while (values[right] - values[left] > 5) left++;
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
