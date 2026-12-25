class Solution {
    public String kthLargestNumber(String[] nums, int k) {
        // The answer is the largest value that at least k entries are greater than or equal to.
        String best = null;
        for (String candidate : nums) {
            int atLeast = 0;
            for (String other : nums) {
                if (compare(other, candidate) >= 0) {
                    atLeast++;
                }
            }
            if (atLeast >= k && (best == null || compare(candidate, best) > 0)) {
                best = candidate;
            }
        }
        return best;
    }

    // Above zero when a is the larger number, zero when they are equal, below zero when b is.
    private static int compare(String a, String b) {
        if (a.length() != b.length()) {
            return a.length() - b.length();
        }
        return a.compareTo(b);
    }
}
