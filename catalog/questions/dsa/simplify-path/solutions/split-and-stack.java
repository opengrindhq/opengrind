class Solution {
    public String simplifyPath(String path) {
        Deque<String> stack = new ArrayDeque<>(); // the names kept so far, the newest last
        String[] parts = path.split("/");
        for (String part : parts) {
            if (part.isEmpty() || part.equals(".")) {
                continue;
            }
            if (part.equals("..")) {
                if (!stack.isEmpty()) { // an empty stack is the root, and nothing is above it
                    stack.pollLast();
                }
            } else {
                stack.addLast(part);
            }
        }
        return "/" + String.join("/", stack);
    }
}
