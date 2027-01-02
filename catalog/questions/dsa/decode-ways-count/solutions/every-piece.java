class Solution {
    public int countCommandUnits(String s) {
        int total = 0;
        for (int start = 0; start < s.length(); start++) {
            for (int end = start; end < s.length(); end++) {
                int width = end - start + 1;
                if (width == 1) {
                    total++;
                } else if (width == 2) {
                    int pair = (s.charAt(start) - '0') * 10 + (s.charAt(end) - '0');
                    if (pair <= 26) total++;
                }
            }
        }
        return total;
    }
}
