class Solution {
    public boolean isValid(String code) {
        Deque<String> stack = new ArrayDeque<>();  // names of the tags still open, newest on top
        boolean closed = false;  // has the outer tag pair ended?
        int i = 0;
        int n = code.length();
        while (i < n) {
            int end = i;  // the last character of the piece that starts at i
            if (stack.isEmpty() && (closed || code.charAt(i) != '<')) return false;
            if (code.charAt(i) != '<') {
                i++;
                continue;
            }
            if (code.startsWith("<![CDATA[", i)) {
                if (stack.isEmpty()) return false;
                int marker = code.indexOf("]]>", i + 9);
                if (marker < 0) return false;
                end = marker + 2;  // everything up to the first ]]> is plain text
                i = end + 1;
            } else if (code.startsWith("</", i)) {
                end = code.indexOf('>', i);
                if (end < 0 || stack.isEmpty()) return false;
                String name = code.substring(i + 2, end);
                if (!name.equals(stack.peek())) return false;  // only the newest open tag may close
                stack.pop();
                if (stack.isEmpty()) closed = true;
                i = end + 1;
            } else {
                end = code.indexOf('>', i);
                if (end < 0) return false;
                String name = code.substring(i + 1, end);
                if (!validName(name)) return false;
                stack.push(name);
                i = end + 1;
            }
        }
        return closed && stack.isEmpty();
    }

    private static boolean validName(String name) {
        if (name.isEmpty() || name.length() > 9) return false;
        for (char ch : name.toCharArray()) {
            if (ch < 'A' || ch > 'Z') return false;
        }
        return true;
    }
}
