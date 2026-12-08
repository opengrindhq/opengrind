class Solution {
    public int[] printCommonElements(int[] tree1, int[] tree2) {
        int[] xs = inOrder(tree1);
        int[] ys = inOrder(tree2);
        List<Integer> common = new ArrayList<>();
        int i = 0, j = 0;
        while (i < xs.length && j < ys.length) {
            if (xs[i] == ys[j]) {
                common.add(xs[i]);
                i++;
                j++;
            } else if (xs[i] < ys[j]) {
                i++;
            } else {
                j++;
            }
        }
        int[] result = new int[common.size()];
        for (int k = 0; k < result.length; k++) result[k] = common.get(k);
        return result;
    }

    private int[] inOrder(int[] levels) {
        int n = levels.length;
        if (n == 0 || levels[0] == -1) return new int[0];
        int[] val = new int[n];
        int[] lft = new int[n];
        int[] rgt = new int[n];
        Arrays.fill(lft, -1);
        Arrays.fill(rgt, -1);
        val[0] = levels[0];
        int count = 1;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        int pos = 1;
        while (!queue.isEmpty() && pos < n) {
            int node = queue.poll();
            for (int side = 0; side < 2 && pos < n; side++, pos++) {
                if (levels[pos] == -1) continue;
                val[count] = levels[pos];
                if (side == 0) lft[node] = count; else rgt[node] = count;
                queue.add(count);
                count++;
            }
        }
        int[] out = new int[count];
        int k = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        int node = 0;
        while (!stack.isEmpty() || node != -1) {
            while (node != -1) {
                stack.push(node);
                node = lft[node];
            }
            node = stack.pop();
            out[k++] = val[node];
            node = rgt[node];
        }
        return out;
    }
}
