class Solution {
    public String removeDuplicates(String s) {
        boolean changed = true;
        while (changed) {
            changed = false;
            StringBuilder out = new StringBuilder();
            int i = 0;
            while (i < s.length()) {
                if (i + 1 < s.length() && s.charAt(i) == s.charAt(i + 1)) {
                    i += 2;
                    changed = true;
                } else {
                    out.append(s.charAt(i));
                    i += 1;
                }
            }
            s = out.toString();
        }
        return s;
    }
}
