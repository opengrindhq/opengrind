class Solution {
    public int minUnhappiness(int[] happiness) {
        int[] values = happiness.clone();
        Arrays.sort(values);
        int total = 0;
        for (int i = 0; i < values.length; i++) {
            total += Math.abs(values[i] - (i + 1));
        }
        return total;
    }
}
