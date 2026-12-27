class Solution {
    public int kthSmallest(int[][] mat, int k) {
        int m = mat.length;
        int[] choice = new int[m]; // the position picked in each row
        // The smallest sums so far, the largest of them on top.
        PriorityQueue<Integer> kept = new PriorityQueue<>(Comparator.reverseOrder());
        int largest = 0;
        while (true) {
            int total = 0;
            for (int r = 0; r < m; r++) total += mat[r][choice[r]];
            kept.add(total);
            if (kept.size() > k) kept.poll(); // one too many: drop the largest
            largest = kept.peek();

            // Move to the next choice: the last row changes fastest.
            int r = m - 1;
            while (r >= 0 && choice[r] == mat[r].length - 1) choice[r--] = 0;
            if (r < 0) return largest;
            choice[r]++;
        }
    }
}
