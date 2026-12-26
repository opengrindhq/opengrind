class Solution {
    public int scoreOfString(String s) {
        int total = 0;
        for (int i = 1; i < s.length(); i++) { // the first letter has no letter before it
            int before = s.charAt(i - 1);
            int here = s.charAt(i);
            int gap = Math.abs(here - before);
            total += gap;
        }
        return total;
    }
}
