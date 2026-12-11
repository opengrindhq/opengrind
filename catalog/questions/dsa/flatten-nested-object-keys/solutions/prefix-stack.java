class Solution {
    public List<String> flattenObject(String text) {
        List<String> out = new ArrayList<>();
        ArrayDeque<String> prefixes = new ArrayDeque<>();  // one path prefix per open object, ending in a dot below the top
        String key = null;
        int i = 0, n = text.length();
        while (i < n) {
            char c = text.charAt(i);
            if (c == '{') {
                prefixes.push(prefixes.isEmpty() ? "" : prefixes.peek() + key + ".");
                key = null;
                i++;
            } else if (c == '}') {
                prefixes.pop();
                i++;
            } else if (c == '"') {
                int j = text.indexOf('"', i + 1);
                if (key == null) {
                    key = text.substring(i + 1, j);
                } else {
                    out.add(prefixes.peek() + key + "=" + text.substring(i, j + 1));
                    key = null;
                }
                i = j + 1;
            } else if (isSpace(c) || c == ',' || c == ':') {
                i++;
            } else {
                // A number, true, false or null runs until the next separator.
                int j = i;
                while (j < n && !isSpace(text.charAt(j)) && text.charAt(j) != ',' && text.charAt(j) != '}') j++;
                out.add(prefixes.peek() + key + "=" + text.substring(i, j));
                key = null;
                i = j;
            }
        }
        return out;
    }

    private static boolean isSpace(char c) {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r';
    }
}
