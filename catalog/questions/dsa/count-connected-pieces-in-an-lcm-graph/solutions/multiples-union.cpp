#include <vector>
using namespace std;

class Solution {
public:
    int countComponents(vector<int>& nums, int threshold) {
        int n = nums.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<int> firstAt(threshold + 1, -1);
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value > threshold) continue;
            for (int m = value; m <= threshold; m += value) {
                if (firstAt[m] < 0) {
                    firstAt[m] = i;
                } else {
                    int a = root(i), b = root(firstAt[m]);
                    if (a != b) parent[a] = b;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (root(i) == i) groups++;
        return groups;
    }
};
