class Solution {
    public String nestFlat(int[] ids, int[] parentIds) {
        Map<Integer, List<Integer>> children = new HashMap<>();
        for (int i = 0; i < ids.length; i++) {
            children.computeIfAbsent(parentIds[i], k -> new ArrayList<>()).add(ids[i]);
        }
        final int COMMA = -1, CLOSE = -2;
        StringBuilder out = new StringBuilder();
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(children.get(0).get(0));
        while (!stack.isEmpty()) {
            int item = stack.pop();
            if (item == COMMA) { out.append(','); continue; }
            if (item == CLOSE) { out.append(']'); continue; }
            out.append(item);
            List<Integer> kids = children.get(item);
            if (kids == null) continue;
            out.append('[');
            stack.push(CLOSE);
            for (int j = kids.size() - 1; j >= 0; j--) {
                if (j < kids.size() - 1) stack.push(COMMA);
                stack.push(kids.get(j));
            }
        }
        return out.toString();
    }
}
