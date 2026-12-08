class Solution {
    public boolean[] findAnswer(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int v = 1; v < n; v++) children.get(parent[v]).add(v);

        // Pre-order with the last child first, reversed: each node comes after its children, in increasing child order.
        int[] preorder = new int[n];
        int count = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            preorder[count++] = v;
            for (int c : children.get(v)) stack.push(c);
        }
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = preorder[n - 1 - i];

        int[] position = new int[n];
        for (int i = 0; i < n; i++) position[order[i]] = i;
        int[] size = new int[n];
        Arrays.fill(size, 1);
        for (int v : order) {
            if (v != 0) size[parent[v]] += size[v];
        }

        // Letters with a separator between each, so odd and even palindromes both have a centre.
        int m = 2 * n + 1;
        char[] text = new char[m];
        Arrays.fill(text, '#');
        for (int i = 0; i < n; i++) text[2 * i + 1] = s.charAt(order[i]);
        int[] radius = new int[m];
        int center = 0, right = 0;
        for (int i = 0; i < m; i++) {
            if (i < right) radius[i] = Math.min(right - i, radius[2 * center - i]);
            while (i - radius[i] - 1 >= 0 && i + radius[i] + 1 < m && text[i - radius[i] - 1] == text[i + radius[i] + 1]) {
                radius[i]++;
            }
            if (i + radius[i] > right) {
                center = i;
                right = i + radius[i];
            }
        }

        boolean[] answer = new boolean[n];
        for (int v = 0; v < n; v++) {
            int r = position[v];
            int left = r - size[v] + 1;
            answer[v] = radius[left + r + 1] >= r - left;
        }
        return answer;
    }
}
