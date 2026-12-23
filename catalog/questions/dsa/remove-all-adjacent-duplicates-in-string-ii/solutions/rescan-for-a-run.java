class Solution {
    public String removeDuplicates(String s, int k) {
        String alphabet = "abcdefghijklmnopqrstuvwxyz";
        while (true) {
            boolean found = false;
            for (char c : alphabet.toCharArray()) {
                int idx = s.indexOf(String.valueOf(c).repeat(k));
                if (idx != -1) {
                    s = s.substring(0, idx) + s.substring(idx + k);
                    found = true;
                    break;
                }
            }
            if (!found) return s;
        }
    }
}
