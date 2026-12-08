class Solution {
    public boolean isValid(String code) {
        Deque<String> stack = new ArrayDeque<>();
        boolean closed = false;
        int i = 0;
        int n = code.length();
        while (i < n) {
            if (stack.isEmpty() && (closed || code.charAt(i) != '<')) return false;
            if (code.charAt(i) != '<') {
                i++;
                continue;
            }
            if (code.startsWith("<![CDATA[", i)) {
                if (stack.isEmpty()) return false;
                int end = code.indexOf("]]>", i + 9);
                if (end < 0) return false;
                i = end + 3;
            } else if (code.startsWith("</", i)) {
                int end = code.indexOf('>', i);
                if (end < 0 || stack.isEmpty() || !stack.peek().equals(code.substring(i + 2, end))) return false;
                stack.pop();
                if (stack.isEmpty()) closed = true;
                i = end + 1;
            } else {
                int end = code.indexOf('>', i);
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
