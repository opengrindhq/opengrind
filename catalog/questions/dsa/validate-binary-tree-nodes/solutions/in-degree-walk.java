class Solution {
    public boolean validateBinaryTreeNodes(int n, int[] leftChild, int[] rightChild) {
        int[] parents = new int[n];
        for (int i = 0; i < n; i++) {
            if (leftChild[i] != -1) parents[leftChild[i]]++;
            if (rightChild[i] != -1) parents[rightChild[i]]++;
        }
        int root = -1, roots = 0;
        for (int i = 0; i < n; i++) {
            if (parents[i] > 1) return false;
            if (parents[i] == 0) {
                root = i;
                roots++;
            }
        }
        if (roots != 1) return false;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(root);
        int seen = 0;
        while (!stack.isEmpty()) {
            int node = stack.pop();
            seen++;
            if (leftChild[node] != -1) stack.push(leftChild[node]);
            if (rightChild[node] != -1) stack.push(rightChild[node]);
        }
        return seen == n;
    }
}
