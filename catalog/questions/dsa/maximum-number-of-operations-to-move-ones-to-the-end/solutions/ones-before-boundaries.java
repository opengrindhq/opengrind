class Solution {
    public int maxOperations(String s) {
        long onesSoFar = 0;
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') {
                onesSoFar++;
            } else if (i > 0 && s.charAt(i - 1) == '1') {
                total += onesSoFar;
            }
        }
        return (int) total;
    }
}
