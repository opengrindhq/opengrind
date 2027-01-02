class Solution {
    public int maxChosen(int[] heights) {
        int[] values = heights.clone();
        Arrays.sort(values);
        int best = 0, left = 0;
        for (int right = 0; right < values.length; right++) {
            // Drop the values more than 5 below the newest one.
            int lowest = values[right] - 5;
            while (values[left] < lowest) left++;
            int kept = right - left + 1;
            best = Math.max(best, kept);
        }
        return best;
    }
}
