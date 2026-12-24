class Solution {
    public boolean validateBinaryTreeNodes(int n, int[] leftChild, int[] rightChild) {
        int[] parentCount = new int[n];
        for (int parent = 0; parent < n; parent++) {
            for (int child : new int[] {leftChild[parent], rightChild[parent]}) {
                if (child != -1) parentCount[child]++;
            }
        }
        List<Integer> roots = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (parentCount[i] > 1) return false;
            if (parentCount[i] == 0) roots.add(i);
        }
        if (roots.size() != 1) return false;
        int root = roots.get(0);
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(root);
        int reached = 0;
        while (!stack.isEmpty()) {
            int node = stack.pop();
            reached++;
            for (int child : new int[] {leftChild[node], rightChild[node]}) {
                if (child != -1) stack.push(child);
            }
        }
        return reached == n;
    }
}
