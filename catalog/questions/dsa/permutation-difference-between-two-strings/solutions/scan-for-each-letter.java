class Solution {
    public int findPermutationDifference(String s, String t) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            for (int j = 0; j < t.length(); j++) {
                if (t.charAt(j) == ch) {
                    int gap = Math.abs(i - j);
                    total += gap;
                    break;
                }
            }
        }
        return total;
    }
}
