class Solution {
    public int[] printCommonElements(int[] tree1, int[] tree2) {
        int[] xs = treeInOrder(tree1);
        int[] ys = treeInOrder(tree2);
        List<Integer> common = new ArrayList<>();
        int i = 0, j = 0;
        while (i < xs.length && j < ys.length) {
            int a = xs[i], b = ys[j];
            if (a == b) {
                common.add(a);
                i++;
                j++;
            } else if (a < b) {
                i++;
            } else {
                j++;
            }
        }
        int[] result = new int[common.size()];
        for (int k = 0; k < result.length; k++) result[k] = common.get(k);
        return result;
    }

    private int[] treeInOrder(int[] levels) {
        int n = levels.length;
        if (n == 0 || levels[0] == -1) return new int[0];
        int[] value = new int[n];
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, -1);
        value[0] = levels[0];
        int count = 1;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        int pos = 1;
        while (!queue.isEmpty() && pos < n) {
            int parent = queue.poll();
            int leftEntry = levels[pos];
            int rightEntry = pos + 1 < n ? levels[pos + 1] : -1;
            if (leftEntry != -1) {
                left[parent] = count;
                queue.add(count);
                value[count] = leftEntry;
                count++;
            }
            if (rightEntry != -1) {
                right[parent] = count;
                queue.add(count);
                value[count] = rightEntry;
                count++;
            }
            pos += 2;
        }
        int[] out = new int[count];
        int k = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        int node = 0;
        while (!stack.isEmpty() || node != -1) {
            while (node != -1) {
                stack.push(node);
                node = left[node];
            }
            node = stack.pop();
            int current = value[node];
            out[k++] = current;
            node = right[node];
        }
        return out;
    }
}
