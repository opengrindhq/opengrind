class Solution {
public:
    int minCameraCover(TreeNode* root) {
        cameras = 0;
        int top = state(root);
        // The root has no parent to take a camera for it.
        int total = top == 0 ? cameras + 1 : cameras;
        return total;
    }

private:
    int cameras = 0;

    // 0: not watched yet, so the parent must take a camera. 1: has a camera. 2: watched by a child's camera.
    int state(TreeNode* node) {
        if (node == nullptr) {
            return 2;
        }
        int left = state(node->left), right = state(node->right);
        int here;
        if (left == 0 || right == 0) {
            cameras++;
            here = 1;
        } else if (left == 1 || right == 1) {
            here = 2;
        } else {
            here = 0;
        }
        return here;
    }
};
