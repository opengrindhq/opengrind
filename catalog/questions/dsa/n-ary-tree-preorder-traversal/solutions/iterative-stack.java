class Solution {
    public int[] preorder(Node root) {
        List<Integer> out = new ArrayList<>();
        if (root != null) {
            Deque<Node> stack = new ArrayDeque<>();
            stack.push(root);
            while (!stack.isEmpty()) {
                Node node = stack.pop();
                out.add(node.val);
                for (int i = node.children.size() - 1; i >= 0; i--) {
                    stack.push(node.children.get(i));
                }
            }
        }
        int[] answer = new int[out.size()];
        for (int i = 0; i < answer.length; i++) answer[i] = out.get(i);
        return answer;
    }
}
