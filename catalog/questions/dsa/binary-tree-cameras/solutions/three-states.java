class Solution {
    private int cameras;

    public int minCameraCover(TreeNode root) {
        cameras = 0;
        if (state(root) == 0) {
            cameras++;
        }
        return cameras;
    }

    // 0: not watched yet, so the parent must put a camera on it. 1: has a camera. 2: watched by a child's camera.
    private int state(TreeNode node) {
        if (node == null) {
            return 2;
        }
        int left = state(node.left), right = state(node.right);
        if (left == 0 || right == 0) {
            cameras++;
            return 1;
        }
        if (left == 1 || right == 1) {
            return 2;
        }
        return 0;
    }
}
