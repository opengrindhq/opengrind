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
            int same = agreeing(a, start, b);
            if (same == length) return length;
        }
        return 0;
    }

    // How many letters agree from the front when b is laid under a at start.
    private static int agreeing(String a, int start, String b) {
        int i = 0;
        while (start + i < a.length() && a.charAt(start + i) == b.charAt(i)) i++;
        return i;
    }
}
