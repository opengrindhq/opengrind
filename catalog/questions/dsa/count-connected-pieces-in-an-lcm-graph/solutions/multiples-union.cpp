#include <vector>
using namespace std;

class Solution {
public:
    int countComponents(vector<int>& nums, int threshold) {
        int n = nums.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        // firstAt[m]: the first index whose value divides m, or -1 while there is none.
        vector<int> firstAt(threshold + 1, -1);
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value > threshold) continue;
            for (int m = value; m <= threshold; m += value) {
                int first = firstAt[m];
                if (first < 0) {
                    firstAt[m] = i;
                } else {
                    int rootI = find(i), rootFirst = find(first);
                    if (rootI != rootFirst) parent[rootI] = rootFirst;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (find(i) == i) groups++;
        return groups;
    }
};
