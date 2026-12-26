class Solution {
    public boolean isValid(String s) {
        boolean changed = true;
        while (changed && !s.isEmpty()) {
            changed = false;
            StringBuilder out = new StringBuilder();
            int i = 0;
            while (i < s.length()) {
                if (s.startsWith("abc", i)) {
                    i += 3;
                    changed = true;
                } else {
                    out.append(s.charAt(i));
                    i += 1;
                }
            }
            s = out.toString();
        }
        return s.isEmpty();
    }
}
