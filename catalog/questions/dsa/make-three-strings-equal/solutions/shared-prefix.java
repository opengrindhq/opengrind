class Solution {
    public int findMinimumOperations(String s1, String s2, String s3) {
        int total = s1.length() + s2.length() + s3.length();
        int limit = Math.min(s1.length(), Math.min(s2.length(), s3.length()));
        int shared = 0;
        while (shared < limit) {
            char letter1 = s1.charAt(shared), letter2 = s2.charAt(shared), letter3 = s3.charAt(shared);
            if (letter1 != letter2 || letter2 != letter3) break;
            shared++;
        }
        if (shared == 0) return -1;
        return total - 3 * shared;
    }
}
