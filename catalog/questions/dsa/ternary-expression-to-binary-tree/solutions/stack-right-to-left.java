class Solution {
    public List<String> ternaryTree(String expression) {
        int n = expression.length();
        char[] value = new char[n];
        int[] left = new int[n];
        int[] right = new int[n];
        int count = 0;
        Deque<Integer> pending = new ArrayDeque<>();
        for (int i = n - 1; i >= 0; i--) {
            char c = expression.charAt(i);
            if (c == '?' || c == ':') continue;
            int id = count++;
            value[id] = c;
            left[id] = -1;
            right[id] = -1;
            if (i + 1 < n && expression.charAt(i + 1) == '?') {
                left[id] = pending.pop();
                right[id] = pending.pop();
            }
            pending.push(id);
        }
        List<String> out = new ArrayList<>();
        List<Integer> order = new ArrayList<>();
        order.add(pending.peek());
        for (int head = 0; head < order.size(); head++) {
            int id = order.get(head);
            if (id < 0) {
                out.add("#");
                continue;
            }
            out.add(String.valueOf(value[id]));
            order.add(left[id]);
            order.add(right[id]);
        }
        while (!out.isEmpty() && out.get(out.size() - 1).equals("#")) {
            out.remove(out.size() - 1);
        }
        return out;
    }
}
