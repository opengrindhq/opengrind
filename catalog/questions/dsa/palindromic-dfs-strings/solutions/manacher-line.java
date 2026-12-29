class Solution {
    public boolean[] findAnswer(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int v = 0; v < n; v++) children.add(new ArrayList<>());
        for (int child = 1; child < n; child++) children.get(parent[child]).add(child);

        // Each node before its children, the last child first. Read backwards, that is every node after
        // its children, in increasing child order.
        List<Integer> preorder = new ArrayList<>();
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int top = stack.pop();
            preorder.add(top);
            for (int child : children.get(top)) stack.push(child);
        }
        int[] order = new int[n];
        for (int k = 0; k < n; k++) order[k] = preorder.get(n - 1 - k);
        char[] line = new char[n];
        for (int k = 0; k < n; k++) line[k] = s.charAt(order[k]);

        // Every node's string is the block of `line` that ends at the node.
        int[] size = new int[n];
        Arrays.fill(size, 1);
        int[] first = new int[n];
        int[] last = new int[n];
        for (int end = 0; end < n; end++) {
            int node = order[end];
            int start = end - size[node] + 1;
            first[node] = start;
            last[node] = end;
            if (node != 0) size[parent[node]] += size[node];
        }

        // A separator on each side of every letter, so odd and even blocks both have a middle.
        StringBuilder builder = new StringBuilder("#");
        for (char letter : line) builder.append(letter).append('#');
        char[] text = builder.toString().toCharArray();
        int m = text.length;

        // radius[i]: how many steps out from i the two sides still match.
        int[] radius = new int[m];
        // The palindrome found so far that ends furthest right.
        int left = 0, right = 0;
        for (int i = 0; i < m; i++) {
            int known = 0;
            if (i < right) {
                int mirror = left + right - i;
                known = Math.min(right - i, radius[mirror]);
            }
            int low = i - known - 1, high = i + known + 1;
            while (low >= 0 && high < m && text[low] == text[high]) {
                low--;
                high++;
            }
            radius[i] = high - i - 1;
            if (high - 1 > right) {
                left = low + 1;
                right = high - 1;
            }
        }

        boolean[] answer = new boolean[n];
        for (int x = 0; x < n; x++) {
            int middle = first[x] + last[x] + 1;
            // Steps from the middle of the block to its last letter.
            int need = last[x] - first[x];
            answer[x] = radius[middle] >= need;
        }
        return answer;
    }
}
