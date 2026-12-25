class Solution {
    public String makeFancyString(String s) {
        while (true) {
            boolean deleted = false;
            for (int i = 0; i + 2 < s.length(); i++) {
                if (s.charAt(i) == s.charAt(i + 1) && s.charAt(i + 1) == s.charAt(i + 2)) {
                    s = s.substring(0, i) + s.substring(i + 1);
                    deleted = true;
                    break;
                }
            }
            if (!deleted) {
                return s;
            }
        }
    }
}
