class Solution {
    public int findMinimumOperations(String s1, String s2, String s3) {
        int total = s1.length() + s2.length() + s3.length();
        int limit = Math.min(s1.length(), Math.min(s2.length(), s3.length()));
        for (int keep = limit; keep > 0; keep--) {
            String start1 = s1.substring(0, keep), start2 = s2.substring(0, keep), start3 = s3.substring(0, keep);
            int moves = total - 3 * keep;
            // Longest first: the first length that works deletes the fewest letters.
            if (start1.equals(start2) && start2.equals(start3)) return moves;
        }
        return -1;
    }
}
