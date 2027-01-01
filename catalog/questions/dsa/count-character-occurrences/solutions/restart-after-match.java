class Solution {
    public int countChar(String s, char c) {
        boolean[] counted = new boolean[s.length()];
        int count = 0;
        boolean found = true;
        while (found) {
            found = false;
            for (int i = 0; i < s.length(); i++) {
                if (s.charAt(i) == c && !counted[i]) {
                    counted[i] = true;
                    count++;
                    found = true;
                    break;
                }
            }
        }
        return count;
    }
}
