class Solution {
    public int minUnhappiness(int[] happiness) {
        int[] values = happiness.clone();
        Arrays.sort(values);
        int total = 0;
        for (int i = 0; i < values.length; i++) {
            int slot = i + 1;
            int gap = Math.abs(values[i] - slot);
            total += gap;
        }
        return total;
    }
}
