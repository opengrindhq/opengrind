#include <string>
#include <vector>
using namespace std;

class Solution {
    // A slice of nums, plus the node and side it hangs from.
    struct Job {
        int lo, hi;
        TreeNode* parent;
        string side;
    };

public:
    TreeNode* constructMaximumBinaryTree(vector<int>& nums) {
        // An explicit list of jobs keeps a 1000-deep tree from overflowing the call stack.
        TreeNode* root = nullptr;
        vector<Job> jobs = {{0, (int)nums.size(), nullptr, ""}};
        while (!jobs.empty()) {
            auto [lo, hi, parent, side] = jobs.back();
            jobs.pop_back();
            int size = hi - lo;
            if (size == 0) continue;
            int top = lo;
            for (int i = lo + 1; i < hi; i++) {
                if (nums[i] > nums[top]) top = i;
            }
            TreeNode* node = new TreeNode(nums[top], nullptr, nullptr);
            if (parent == nullptr) {
                root = node;
            } else if (side == "left") {
                parent->left = node;
            } else {
                parent->right = node;
            }
            jobs.push_back({lo, top, node, "left"});
            jobs.push_back({top + 1, hi, node, "right"});
        }
        return root;
    }
};
