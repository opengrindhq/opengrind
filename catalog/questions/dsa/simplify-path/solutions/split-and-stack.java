class Solution {
    public String simplifyPath(String path) {
        Deque<String> stack = new ArrayDeque<>();
        for (String part : path.split("/")) {
            if (part.isEmpty() || part.equals(".")) {
                continue;
            }
            if (part.equals("..")) {
                if (!stack.isEmpty()) {
                    stack.pollLast();
                }
            } else {
                stack.addLast(part);
            }
        }
        StringBuilder result = new StringBuilder();
        for (String name : stack) {
            result.append('/').append(name);
        }
        return result.length() == 0 ? "/" : result.toString();
    }
}
