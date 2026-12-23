class Solution {
    public boolean verifyPreorder(int[] preorder) {
        // Each job is {start, end, low, high}: the listing from start to end must be a tree whose values sit in (low, high).
        Deque<int[]> jobs = new ArrayDeque<>();
        jobs.push(new int[] {0, preorder.length, 0, Integer.MAX_VALUE});
        while (!jobs.isEmpty()) {
            int[] job = jobs.pop();
            int start = job[0], end = job[1], low = job[2], high = job[3];
            if (start >= end) continue;
            int root = preorder[start];
            if (root <= low || root >= high) return false;
            int split = start + 1;
            while (split < end && preorder[split] < root) split++;
            for (int k = start + 1; k < split; k++) {
                if (preorder[k] <= low || preorder[k] >= root) return false;
            }
            for (int k = split; k < end; k++) {
                if (preorder[k] <= root || preorder[k] >= high) return false;
            }
            jobs.push(new int[] {start + 1, split, low, root});
            jobs.push(new int[] {split, end, root, high});
        }
        return true;
    }
}
