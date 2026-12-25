class Solution {
    private final List<Integer> out = new ArrayList<>();

    public int[] preorder(Node root) {
        out.clear();
        walk(root);
        int[] answer = new int[out.size()];
        for (int i = 0; i < answer.length; i++) answer[i] = out.get(i);
        return answer;
    }

    private void walk(Node node) {
        if (node == null) return;
        int value = node.val;
        out.add(value);
        for (Node child : node.children) walk(child);
    }
}
