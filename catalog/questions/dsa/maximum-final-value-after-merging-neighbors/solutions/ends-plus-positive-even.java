class Solution {
    public int maxFinal(int[] values) {
        int last = values.length - 1;
        int total = 0;
        for (int i = 0; i <= last; i += 2) {
            // An end can't be removed, so it always counts. Any other value counts only if it helps.
            boolean isEnd = i == 0 || i == last;
            int gain = isEnd ? values[i] : Math.max(0, values[i]);
            total += gain;
        }
        return total;
    }
}
