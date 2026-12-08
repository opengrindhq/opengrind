class Solution {
    public int reverseDegree(String s) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            int weight = 27 - (s.charAt(i) - 'a' + 1);
            total += weight * (i + 1);
        }
        return total;
    }
}
