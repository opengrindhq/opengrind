class Solution {
    public String getDirections(TreeNode root, int startValue, int destValue) {
        Map<Integer, Integer> parentOf = new HashMap<>();
        Map<Integer, Character> sideOf = new HashMap<>();
        Deque<TreeNode> queue = new ArrayDeque<>();
        queue.add(root);
        while (!queue.isEmpty()) {
            TreeNode node = queue.poll();
            if (node.left != null) {
                parentOf.put(node.left.val, node.val);
                sideOf.put(node.left.val, 'L');
                queue.add(node.left);
            }
            if (node.right != null) {
                parentOf.put(node.right.val, node.val);
                sideOf.put(node.right.val, 'R');
                queue.add(node.right);
            }
        }
        Set<Integer> aboveStart = new HashSet<>();
        aboveStart.add(startValue);
        int value = startValue;
        while (parentOf.containsKey(value)) {
            value = parentOf.get(value);
            aboveStart.add(value);
        }
        int lca = destValue;
        StringBuilder down = new StringBuilder();
        while (!aboveStart.contains(lca)) {
            down.append(sideOf.get(lca));
            lca = parentOf.get(lca);
        }
        int ups = 0;
        value = startValue;
        while (value != lca) {
            value = parentOf.get(value);
            ups++;
        }
        StringBuilder answer = new StringBuilder();
        for (int i = 0; i < ups; i++) {
            answer.append('U');
        }
        answer.append(down.reverse());
        return answer.toString();
    }
}
