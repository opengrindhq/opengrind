class Solution {
    public int longestSortedSubstring(String s) {
        int zeros = 0;  // longest run that ends here in a 0, so all of it is 0s
        int ones = 0;   // longest run that ends here in a 1
        int best = 0;
        for (int i = 0; i < s.length(); i += 2) {
            char a = s.charAt(i), b = s.charAt(i + 1);
            if (a != b) {
                int inside = Math.max(zeros, ones) + 1;  // use it as 10 and stop after the 1
                best = Math.max(best, inside);
                ones = zeros + 2;
                zeros = 1;
            } else if (a == '0') {
                zeros += 2;
                ones = 0;
            } else {
                ones = Math.max(zeros, ones) + 2;
                zeros = 0;
            }
            best = Math.max(best, Math.max(zeros, ones));
        }
        return best;
    }
}
