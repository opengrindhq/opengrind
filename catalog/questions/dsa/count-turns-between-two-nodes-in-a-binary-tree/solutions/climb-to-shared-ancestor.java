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

        // Every node from source up to the root, source included.
        int value = source;
        Set<Integer> aboveSource = new HashSet<>();
        aboveSource.add(value);
        while (parent.containsKey(value)) {
            value = parent.get(value);
            aboveSource.add(value);
        }

        // Climb from destination to the first node that is also above source.
        int meet = destination;
        List<Character> destLabels = new ArrayList<>();
        while (!aboveSource.contains(meet)) {
            char label = side.get(meet);
            meet = parent.get(meet);
            destLabels.add(label);
        }

        value = source;
        List<Character> sourceLabels = new ArrayList<>();
        while (value != meet) {
            char label = side.get(value);
            value = parent.get(value);
            sourceLabels.add(label);
        }

        // The path climbs with sourceLabels, then goes down with destLabels reversed.
        List<Character> path = new ArrayList<>(sourceLabels);
        for (int i = destLabels.size() - 1; i >= 0; i--) path.add(destLabels.get(i));
        int turns = 0;
        for (int i = 1; i < path.size(); i++) {
            char before = path.get(i - 1);
            char after = path.get(i);
            if (before != after) turns++;
        }
        return turns;
    }
}
