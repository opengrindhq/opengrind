class Solution {
    public List<String> prettyPrint(String text) {
        List<String> lines = new ArrayList<>();
        int depth = 0;
        StringBuilder pending = new StringBuilder();
        for (char ch : text.toCharArray()) {
            if (ch == '{' || ch == '[') {
                lines.add(indent(depth) + pending + ch);
                depth++;
                pending.setLength(0);
            } else if (ch == '}' || ch == ']') {
                if (pending.length() > 0) lines.add(indent(depth) + pending);
                depth--;
                pending.setLength(0);
                pending.append(ch);
            } else if (ch == ',') {
                lines.add(indent(depth) + pending + ",");
                pending.setLength(0);
            } else {
                pending.append(ch);
            }
        }
        if (pending.length() > 0) lines.add(indent(depth) + pending);
        return lines;
    }

    private String indent(int depth) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < depth; i++) sb.append("    ");
        return sb.toString();
    }
}
