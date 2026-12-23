#include <climits>
#include <vector>
using namespace std;

class Solution {
    // The listing from start to end must be a tree whose values sit in (low, high).
    struct Job {
        int start, end, low, high;
    };

public:
    bool verifyPreorder(vector<int>& preorder) {
        vector<Job> jobs = {{0, (int)preorder.size(), 0, INT_MAX}};
        while (!jobs.empty()) {
            auto [start, end, low, high] = jobs.back();
            jobs.pop_back();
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
            jobs.push_back({start + 1, split, low, root});
            jobs.push_back({split, end, root, high});
        }
        return true;
    }
};
