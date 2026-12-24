#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int largestComponentSize(vector<int>& nums) {
        int n = nums.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int i) {
            while (parent[i] != i) i = parent[i];
            return i;
        };

        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int shared = gcd(nums[i], nums[j]);
                if (shared > 1) {
                    int rootI = find(i), rootJ = find(j);
                    parent[rootI] = rootJ;
                }
            }
        }

        vector<int> sizes(n, 0);
        int best = 0;
        for (int k = 0; k < n; k++) {
            int root = find(k);
            best = max(best, ++sizes[root]);
        }
        return best;
    }
};
