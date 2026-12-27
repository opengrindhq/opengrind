class Solution {
    public String nestFlat(int[] ids, int[] parentIds) {
        Map<Integer, List<Integer>> children = new HashMap<>();
        for (int i = 0; i < ids.length; i++) {
            int node = ids[i], parent = parentIds[i];
            List<Integer> siblings = children.computeIfAbsent(parent, k -> new ArrayList<>());
            siblings.add(node);
        }
        int root = children.get(0).get(0);
        final int COMMA = -1, CLOSE = -2; // ids are never negative
        StringBuilder written = new StringBuilder();
        Deque<Integer> stack = new ArrayDeque<>(); // what is still to write, next piece on top
        stack.push(root);
        while (!stack.isEmpty()) {
            int item = stack.pop();
            if (item == COMMA) { written.append(','); continue; }
            if (item == CLOSE) { written.append(']'); continue; }
            written.append(item);
            List<Integer> kids = children.get(item);
            if (kids == null) continue;
            written.append('[');
            stack.push(CLOSE);
            // Last child first, so the first child ends on top.
            for (int j = kids.size() - 1; j >= 0; j--) {
                if (j < kids.size() - 1) stack.push(COMMA);
                stack.push(kids.get(j));
            }
        }
        return written.toString();
    }
}
