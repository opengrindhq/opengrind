class Solution {
    public Node buildTree(String s) {
        Map<Integer, Node> nodeAt = new HashMap<>(); // Each node, by the position of its opening bracket.
        Node root = null;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) != '(') continue;
            Node node = new Node(nodeAt.size() + 1, new ArrayList<>());
            nodeAt.put(i, node);
            // Look back, past every pair that has closed, for the nearest bracket still open.
            int closed = 0;
            int j = i - 1;
            while (j >= 0) {
                if (s.charAt(j) == ')') closed++;
                else if (closed > 0) closed--;
                else break;
                j--;
            }
            if (j < 0) {
                root = node;
            } else {
                Node parent = nodeAt.get(j);
                parent.children.add(node);
            }
        }
        return root;
    }
}
