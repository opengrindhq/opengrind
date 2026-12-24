#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minCameraCover(TreeNode* root) {
        nodes.clear();
        around.clear();
        gather(root, -1);
        int n = nodes.size();
        for (int k = 0; k <= n; k++) {
            // The places in nodes of the k cameras, in increasing order.
            vector<int> cameras(k);
            iota(cameras.begin(), cameras.end(), 0);
            do {
                vector<bool> chosen(n, false);
                for (int camera : cameras) chosen[camera] = true;
                int bare = firstBare(chosen);
                if (bare == -1) return k;
            } while (nextSet(cameras, n));
        }
        return n;
    }

private:
    vector<TreeNode*> nodes;
    // For each node's place in nodes: the places from which a camera watches it.
    vector<vector<int>> around;

    void gather(TreeNode* node, int parent) {
        if (node == nullptr) return;
        int place = nodes.size();
        nodes.push_back(node);
        around.push_back({place});
        if (parent != -1) {
            around[place].push_back(parent);
            around[parent].push_back(place);
        }
        gather(node->left, place);
        gather(node->right, place);
    }

    // The first node that no camera watches, or -1.
    int firstBare(const vector<bool>& chosen) {
        for (int i = 0; i < (int)chosen.size(); i++) {
            bool watched = false;
            for (int w : around[i]) {
                if (chosen[w]) watched = true;
            }
            if (!watched) return i;
        }
        return -1;
    }

    // Moves on to the next set of the same size. False after the last one.
    bool nextSet(vector<int>& cameras, int n) {
        int k = cameras.size();
        int i = k - 1;
        while (i >= 0 && cameras[i] == n - k + i) i--;
        if (i < 0) return false;
        cameras[i]++;
        for (int j = i + 1; j < k; j++) cameras[j] = cameras[j - 1] + 1;
        return true;
    }
};
