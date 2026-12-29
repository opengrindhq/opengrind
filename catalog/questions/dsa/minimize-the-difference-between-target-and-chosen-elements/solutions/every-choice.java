class Solution {
    public int minimizeTheDifference(List<List<Integer>> mat, int target) {
        return pick(mat, target, 0, 0);
    }

    // The smallest gap we can end with, when rows before r are used and add up to `total`.
    private int pick(List<List<Integer>> mat, int target, int r, int total) {
        if (r == mat.size()) {
            int gap = Math.abs(target - total);
            return gap;
        }
        int best = Integer.MAX_VALUE;
        for (int value : mat.get(r)) {
            best = Math.min(best, pick(mat, target, r + 1, total + value));
        }
        return best;
    }
}
