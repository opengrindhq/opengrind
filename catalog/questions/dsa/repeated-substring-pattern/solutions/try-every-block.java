class Solution {
    public boolean repeatedSubstringPattern(String s) {
        int n = s.length();
        for (int k = 1; k <= n / 2; k++) {
            int overlap = n - k;  // letters of s that lie over a copy of s moved k places
            int same = 0;
            int spare = n % k;
            if (spare == 0) {
                while (same < overlap && s.charAt(k + same) == s.charAt(same)) {
                    same++;
                }
                if (same == overlap) {
                    return true;
                }
            }
        }
        return false;
    }
}
