class Solution {
    public String removeOccurrences(String s, String part) {
        StringBuilder out = new StringBuilder();
        int m = part.length();
        for (char ch : s.toCharArray()) {
            out.append(ch);
            // A copy is complete only when its last letter lands, so look at the top m letters (or all, if fewer).
            int start = Math.max(0, out.length() - m);
            String top = out.substring(start);
            if (top.equals(part)) {
                out.setLength(start);
            }
        }
        return out.toString();
    }
}
