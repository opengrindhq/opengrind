class Solution {
    public boolean checkValidCuts(int n, int[][] rectangles) {
        for (int lo = 0; lo < 2; lo++) {
            int hi = lo + 2;
            // A line only needs to sit at the end of some block, so those ends are the only places to try.
            TreeSet<Integer> distinct = new TreeSet<>();
            for (int[] block : rectangles) distinct.add(block[hi]);
            List<Integer> ends = new ArrayList<>(distinct);
            for (int i = 0; i < ends.size(); i++) {
                for (int j = i + 1; j < ends.size(); j++) {
                    if (fits(rectangles, lo, hi, ends.get(i), ends.get(j))) return true;
                }
            }
        }
        return false;
    }

    // Two lines at `first` and `second` along one direction: every block must sit wholly in one strip,
    // and each of the three strips must hold a block.
    private boolean fits(int[][] rectangles, int lo, int hi, int first, int second) {
        int[] counts = new int[3];
        for (int[] block : rectangles) {
            int start = block[lo], end = block[hi];
            if (end <= first) counts[0]++;
            else if (start >= second) counts[2]++;
            else if (start >= first && end <= second) counts[1]++;
            else {
                boolean valid = false;
                return valid;
            }
        }
        boolean valid = counts[0] > 0 && counts[1] > 0 && counts[2] > 0;
        return valid;
    }
}
