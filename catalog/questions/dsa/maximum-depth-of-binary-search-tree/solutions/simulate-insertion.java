class Solution {
    private static class Node {
        int val;
        Node left, right;

        Node(int val) {
            this.val = val;
        }
    }

    public int maxDepth(int[] arr) {
        Node root = new Node(arr[0]);
        int best = 1;
        for (int i = 1; i < arr.length; i++) {
            int x = arr[i];
            Node below = root;
            int d = 1;
            while (below != null) {
                Node cur = below;
                d++;
                if (x < cur.val) {
                    below = cur.left;
                    if (below == null) cur.left = new Node(x);
                } else {
                    below = cur.right;
                    if (below == null) cur.right = new Node(x);
                }
            }
            best = Math.max(best, d);
        }
        return best;
    }
}
