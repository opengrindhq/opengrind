class Solution {
    private Node mergeChains(Node a, Node b) {
        Node head = null;
        Node tail = null;
        while (a != null && b != null) {
            Node pick;
            if (a.val <= b.val) {
                pick = a;
                a = a.child;
            } else {
                pick = b;
                b = b.child;
            }
            if (tail == null) head = pick;
            else tail.child = pick;
            tail = pick;
        }
        Node rest = a != null ? a : b;
        if (tail == null) return rest;
        tail.child = rest;
        return head;
    }

    public int[] flatten(Node head) {
        List<Node> chains = new ArrayList<>();
        for (Node node = head; node != null; node = node.next) chains.add(node);
        while (chains.size() > 1) {
            List<Node> paired = new ArrayList<>();
            for (int i = 0; i < chains.size(); i += 2) {
                Node left = chains.get(i);
                if (i + 1 < chains.size()) {
                    Node right = chains.get(i + 1);
                    paired.add(mergeChains(left, right));
                } else {
                    paired.add(left);  // no partner this round: carry it over
                }
            }
            chains = paired;
        }
        List<Integer> values = new ArrayList<>();
        for (Node node = chains.isEmpty() ? null : chains.get(0); node != null; node = node.child) {
            values.add(node.val);
        }
        int[] out = new int[values.size()];
        for (int i = 0; i < out.length; i++) out[i] = values.get(i);
        return out;
    }
}
