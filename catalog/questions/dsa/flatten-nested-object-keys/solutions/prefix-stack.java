class Solution {
    public List<String> flattenObject(String text) {
        List<String> out = new ArrayList<>();
        ArrayDeque<String> prefixes = new ArrayDeque<>();  // one path prefix per open object, ending in a dot below the top
        String key = null;  // the key waiting for its value
        int i = 0, n = text.length();
        while (i < n) {
            char c = text.charAt(i);
            int j = i + 1;  // one past the end of the piece that starts at i
            if (c == '{') {
                prefixes.push(prefixes.isEmpty() ? "" : prefixes.peek() + key + ".");
                key = null;
            } else if (c == '}') {
                prefixes.pop();
            } else if (c == '"') {
                j = text.indexOf('"', i + 1) + 1;
                if (key == null) {
                    key = text.substring(i + 1, j - 1);
                } else {
                    out.add(prefixes.peek() + key + "=" + text.substring(i, j));
                    key = null;
                }
            } else if (!isSpace(c) && c != ',' && c != ':') {
                // A number, true, false or null runs until the next separator.
                while (j < n && !isSpace(text.charAt(j)) && text.charAt(j) != ',' && text.charAt(j) != '}') j++;
                out.add(prefixes.peek() + key + "=" + text.substring(i, j));
                key = null;
            }
            // Step over the spaces, commas and colons before the next piece.
            i = j;
            while (i < n && (isSpace(text.charAt(i)) || text.charAt(i) == ',' || text.charAt(i) == ':')) i++;
        }
        return out;
    }

    private static boolean isSpace(char c) {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r';
    }
}
