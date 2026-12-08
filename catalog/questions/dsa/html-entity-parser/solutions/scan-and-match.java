class Solution {
    public String entityParser(String text) {
        String[] codes = {"&quot;", "&apos;", "&amp;", "&gt;", "&lt;", "&frasl;"};
        String[] chars = {"\"", "'", "&", ">", "<", "/"};
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < text.length()) {
            boolean matched = false;
            if (text.charAt(i) == '&') {
                for (int c = 0; c < codes.length; c++) {
                    if (text.startsWith(codes[c], i)) {
                        out.append(chars[c]);
                        i += codes[c].length();
                        matched = true;
                        break;
                    }
                }
            }
            if (!matched) {
                out.append(text.charAt(i));
                i++;
            }
        }
        return out.toString();
    }
}
