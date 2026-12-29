class Solution {
    public int[] leafNodes(int[] preorder) {
        List<Integer> leaves = new ArrayList<>();
        List<Integer> waiting = new ArrayList<>(); // nodes with a free child place, newest last
        List<Integer> lefts = new ArrayList<>(); // the left entry of each waiting node, once it is read
        for (int entry : preorder) {
            if (!waiting.isEmpty()) {
                int parent = waiting.get(waiting.size() - 1);
                if (lefts.size() < waiting.size()) {
                    lefts.add(entry); // the newest node's left place was free
                } else {
                    int left = lefts.remove(lefts.size() - 1); // entry fills the right place, so parent is done
                    waiting.remove(waiting.size() - 1);
                    if (left == -1 && entry == -1) {
                        leaves.add(parent);
                    }
                }
            }
            if (entry != -1) {
                waiting.add(entry); // a node waits for its own two children
            }
        }
        int[] result = new int[leaves.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = leaves.get(i);
        }
        return result;
    }
}
