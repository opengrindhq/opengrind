class Solution {
    public String joinByOverlap(String str1, String str2) {
        int first = overlap(str1, str2);
        int second = overlap(str2, str1);
        return first >= second ? str1 + str2 : str2 + str1;
    }

    // Longest prefix of b that is also a suffix of a.
    private static int overlap(String a, String b) {
        int n = a.length();
        for (int length = Math.min(n, b.length()); length > 0; length--) {
            int start = n - length;  // the suffix of this length begins here
            int same = 0;
            while (same < length && a.charAt(start + same) == b.charAt(same)) same++;
            int missing = length - same;  // letters not agreed on
            if (missing == 0) return length;
        }
        return 0;
    }
}
