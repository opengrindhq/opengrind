class Solution {
    public int minimizeMax(int[] nums, int p) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int inf = Integer.MAX_VALUE; // too few values for that many pairs
        // row[k] is the smallest widest gap that k pairs can have, using only the first i sorted values.
        int[] older = new int[p + 1]; // the first 0 values
        Arrays.fill(older, inf);
        older[0] = 0;
        int[] prior = older.clone(); // the first 1 value
        for (int i = 2; i <= values.length; i++) {
            int left = values[i - 2];
            int right = values[i - 1];
            int gap = right - left;
            int[] row = new int[p + 1];
            for (int k = 1; k <= p; k++) {
                int skip = prior[k]; // the newest value stays alone
                int before = older[k - 1]; // or it pairs with the value before it, on top of k - 1 pairs
                int widest = Math.max(before, gap);
                row[k] = Math.min(skip, widest);
            }
            older = prior;
            prior = row;
        }
        return prior[p];
    }
}
