class Solution {
    public boolean checkDistances(String s, int[] distance) {
        for (int i = 0; i < s.length(); i++) {
            int between = 0;
            int j = i + 1;
            while (j < s.length() && s.charAt(j) != s.charAt(i)) {
                between++;
                j++;
            }
            int asked = distance[s.charAt(i) - 'a'];
            if (j < s.length() && between != asked) {
                return false;
            }
        }
        return true;
    }
}
