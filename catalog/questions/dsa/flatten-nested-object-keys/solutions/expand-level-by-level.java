class Solution {
    // One key with its value: a leaf's text, or the entries of an object.
    private static class Entry {
        final String key;
        final String leaf;
        final List<Entry> children;

        Entry(String key, String leaf, List<Entry> children) {
            this.key = key;
            this.leaf = leaf;
            this.children = children;
        }
    }

    public List<String> flattenObject(String text) {
        List<Entry> entries = parse(text);
        // Each pass opens every object one level, until no object is left.
        while (anyObject(entries)) {
            List<Entry> opened = new ArrayList<>();
            for (Entry e : entries) {
                if (e.children != null) {
                    for (Entry child : e.children) {
                        opened.add(new Entry(e.key + "." + child.key, child.leaf, child.children));
                    }
                } else {
                    opened.add(e);
                }
            }
            entries = opened;
        }
        List<String> out = new ArrayList<>();
        for (Entry e : entries) out.add(e.key + "=" + e.leaf);
        return out;
    }

    private static boolean anyObject(List<Entry> entries) {
        for (Entry e : entries) if (e.children != null) return true;
        return false;
    }

    // Reads the object into nested lists of entries; a leaf value is its text.
    private static List<Entry> parse(String text) {
        List<Entry> root = new ArrayList<>();
        ArrayDeque<List<Entry>> stack = new ArrayDeque<>();
        String key = null;
        int i = 0, n = text.length();
        while (i < n) {
            char c = text.charAt(i);
            if (c == '{') {
                List<Entry> child = new ArrayList<>();
                if (stack.isEmpty()) root = child;
                else stack.peek().add(new Entry(key, null, child));
                stack.push(child);
                key = null;
                i++;
            } else if (c == '}') {
                stack.pop();
                i++;
            } else if (isSpace(c) || c == ',' || c == ':') {
                i++;
            } else {
                int j = i + 1;
                if (c == '"') {
                    j = text.indexOf('"', i + 1) + 1;
                } else {
                    while (j < n && !isSpace(text.charAt(j)) && text.charAt(j) != ',' && text.charAt(j) != '}') j++;
                }
                if (key == null) {
                    key = text.substring(i + 1, j - 1);
                } else {
                    stack.peek().add(new Entry(key, text.substring(i, j), null));
                    key = null;
                }
                i = j;
            }
        }
        return root;
    }

    private static boolean isSpace(char c) {
        return c == ' ' || c == '\t' || c == '\n' || c == '\r';
    }
}
