class Solution {
    public int countTurns(TreeNode root, int source, int destination) {
        Map<Integer, Integer> parent = new HashMap<>();
        Map<Integer, Character> side = new HashMap<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left != null) {
                parent.put(node.left.val, node.val);
                side.put(node.left.val, 'L');
                stack.push(node.left);
            }
            if (node.right != null) {
                parent.put(node.right.val, node.val);
                side.put(node.right.val, 'R');
                stack.push(node.right);
            }
        }
        Set<Integer> aboveSource = new HashSet<>();
        aboveSource.add(source);
        int node = source;
        while (parent.containsKey(node)) {
            node = parent.get(node);
            aboveSource.add(node);
        }
        List<Character> destLabels = new ArrayList<>();
        node = destination;
        while (!aboveSource.contains(node)) {
            destLabels.add(side.get(node));
            node = parent.get(node);
        }
        int meet = node;
        List<Character> path = new ArrayList<>();
        node = source;
        while (node != meet) {
            path.add(side.get(node));
            node = parent.get(node);
        }
        for (int i = destLabels.size() - 1; i >= 0; i--) path.add(destLabels.get(i));
        int turns = 0;
        for (int i = 1; i < path.size(); i++) {
            if (!path.get(i).equals(path.get(i - 1))) turns++;
        }
        return turns;
    }
}
