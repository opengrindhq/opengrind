class Solution {
    public int countCommandUnits(String s) {
        int total = s.length();
        for (int i = 0; i + 1 < s.length(); i++) {
            int pair = (s.charAt(i) - '0') * 10 + (s.charAt(i + 1) - '0');
            if (pair <= 26) total++;
        }
        return total;
    }
}
