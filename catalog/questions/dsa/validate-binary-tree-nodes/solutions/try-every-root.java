class Solution {
    public boolean validateBinaryTreeNodes(int n, int[] leftChild, int[] rightChild) {
        for (int root = 0; root < n; root++) {
            boolean[] seen = new boolean[n];
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(root);
            boolean repeated = false;
            int reached = 0;
            while (!stack.isEmpty()) {
                int node = stack.pop();
                if (seen[node]) {
                    repeated = true;
                    break;
                }
                seen[node] = true;
                reached++;
                for (int child : new int[] {leftChild[node], rightChild[node]}) {
                    if (child != -1) stack.push(child);
                }
            }
            if (!repeated && reached == n) return true;
        }
        return false;
    }
}
