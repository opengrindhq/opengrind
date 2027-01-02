class Solution {
    public int longestSortedSubstring(String s) {
        int n = s.length();
        int best = 0;
        for (int start = 0; start < n; start++) {
            StringBuilder built = new StringBuilder();  // the longest run that begins at start
            int i = start;  // the first position not in the run yet
            while (i < n) {
                boolean hasOne = built.length() > 0 && built.charAt(built.length() - 1) == '1';
                boolean mixed = s.charAt(i) != s.charAt(i ^ 1);  // i ^ 1 is the other position of the pair
                if (mixed && i % 2 == 1) {  // only at the start: begin with the pair's 0
                    built.append('0');
                    i += 1;
                } else if (mixed && hasOne) {  // its 1 fits, its 0 doesn't
                    built.append('1');
                    i += 1;
                    break;
                } else if (mixed) {
                    built.append("01");
                    i += 2;
                } else if (hasOne && s.charAt(i) == '0') {
                    break;
                } else {
                    built.append(s.charAt(i));
                    i += 1;
                }
            }
            int length = built.length();
            best = Math.max(best, length);
        }
        return best;
    }
}
