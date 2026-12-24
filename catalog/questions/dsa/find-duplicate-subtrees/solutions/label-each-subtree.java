class Solution {
    public TreeNode[] findDuplicateSubtrees(TreeNode root) {
        Map<String, Integer> numbers = new HashMap<>();
        Map<Integer, Integer> seen = new HashMap<>();
        List<TreeNode> answer = new ArrayList<>();
        label(root, numbers, seen, answer);
        return answer.toArray(new TreeNode[0]);
    }

    // Each distinct subtree gets a number; 0 stands for a missing child.
    private int label(TreeNode node, Map<String, Integer> numbers, Map<Integer, Integer> seen, List<TreeNode> answer) {
        if (node == null) return 0;
        int left = label(node.left, numbers, seen, answer);
        int right = label(node.right, numbers, seen, answer);
        String key = node.val + "," + left + "," + right;
        if (!numbers.containsKey(key)) numbers.put(key, numbers.size() + 1);
        int number = numbers.get(key);
        int copies = seen.merge(number, 1, Integer::sum);
        if (copies == 2) answer.add(node);
        return number;
    }
}
