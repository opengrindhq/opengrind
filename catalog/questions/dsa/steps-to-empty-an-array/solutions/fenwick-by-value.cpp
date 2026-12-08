#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOperationsToEmptyArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> tree(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            tree[i] += 1;
            int parent = i + (i & -i);
            if (parent <= n) tree[parent] += tree[i];
        }
        auto remainingBefore = [&](int i) {
            long long total = 0;
            for (; i > 0; i -= i & -i) total += tree[i];
            return total;
        };
        auto removeAt = [&](int pos) {
            for (int i = pos + 1; i <= n; i += i & -i) tree[i]--;
        };
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        int front = 0;
        long long operations = 0;
        for (int pos : order) {
            long long rotations;
            if (pos >= front) {
                rotations = remainingBefore(pos) - remainingBefore(front);
            } else {
                rotations = remainingBefore(n) - remainingBefore(front) + remainingBefore(pos);
            }
            operations += rotations + 1;
            removeAt(pos);
            front = pos + 1;
        }
        return operations;
    }
};
