class Solution {
    public int numEquivDominoPairs(int[][] dominoes) {
        int[] counts = new int[100];
        int total = 0;
        for (int[] d : dominoes) {
            int small = Math.min(d[0], d[1]);
            int large = Math.max(d[0], d[1]);
            int key = small * 10 + large;  // 2 and 5 become 25
            int before = counts[key];
            total += before;
            counts[key] = before + 1;
        }
        return total;
    }
}
