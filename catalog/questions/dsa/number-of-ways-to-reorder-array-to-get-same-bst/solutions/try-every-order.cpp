#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
    // children[v] = {left child, right child}; 0 means no child.
    vector<array<int, 2>> build(const vector<int>& order) {
        vector<array<int, 2>> children(order.size() + 1, {0, 0});
        for (size_t i = 1; i < order.size(); i++) {
            int v = order[i];
            int cur = order[0];
            while (true) {
                int side = v < cur ? 0 : 1;
                if (children[cur][side] == 0) {
                    children[cur][side] = v;
                    break;
                }
                cur = children[cur][side];
            }
        }
        return children;
    }

public:
    int numOfWays(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        auto target = build(nums);
        vector<int> order = nums;
        sort(order.begin(), order.end());
        long long count = 0;
        do {
            auto tree = build(order);
            if (tree == target) count++;
        } while (next_permutation(order.begin(), order.end()));
        return (int)((count - 1) % MOD);  // nums itself is one of the matches
    }
};
