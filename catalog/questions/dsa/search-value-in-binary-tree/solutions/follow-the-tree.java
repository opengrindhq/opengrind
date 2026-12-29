class Solution {
    public boolean containsValue(int[] tree, int x) {
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        int nextEntry = 1;
        while (!queue.isEmpty()) {
            int i = queue.poll();
            int value = tree[i];
            if (value == x) return true;
            int left = nextEntry;
            int right = nextEntry + 1;
            nextEntry += 2;
            for (int child : new int[] {left, right}) {
                if (child < tree.length && tree[child] != -1) queue.add(child);
            }
        }
        return false;
    }
}
