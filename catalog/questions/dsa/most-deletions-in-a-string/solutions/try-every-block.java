class Solution {
    public int maxDeleteOperations(String s) {
        int most = mostFrom(s);
        return most;
    }

    private int mostFrom(String left) {
        int best = 1; // delete everything that is left
        for (int size = 1; size <= left.length() / 2; size++) {
            String block = left.substring(0, size);
            if (left.startsWith(block, size)) {
                String rest = left.substring(size);
                int after = mostFrom(rest);
                best = Math.max(best, 1 + after);
            }
        }
        return best;
    }
}
