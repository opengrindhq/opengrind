class Solution {
    public int findMinimumOperations(String s1, String s2, String s3) {
        int shared = 0;
        int limit = Math.min(s1.length(), Math.min(s2.length(), s3.length()));
        while (shared < limit && s1.charAt(shared) == s2.charAt(shared) && s2.charAt(shared) == s3.charAt(shared)) {
            shared++;
        }
        if (shared == 0) return -1;
        return s1.length() + s2.length() + s3.length() - 3 * shared;
    }
}
