#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long countOperationsToEmptyArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> tree = buildTree(n);
        auto remainingBefore = [&](int i) {
            // Numbers still present among the first i spots.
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
        int front = 0;  // the spot the front has reached, counted in the original array
        long long operations = 0;
        for (int pos : order) {
            long long beforeFront = remainingBefore(front);
            long long beforePos = remainingBefore(pos);
            long long rotations;
            if (pos >= front) {
                rotations = beforePos - beforeFront;
            } else {
                long long remaining = remainingBefore(n);
                rotations = remaining - beforeFront + beforePos;
            }
            operations += rotations + 1;
            removeAt(pos);
            front = pos + 1;
        }
        return operations;
    }

private:
    // tree[i] (1-based) counts the numbers left in block i: the last `size` of the first i spots.
    static vector<int> buildTree(int n) {
        vector<int> tree(n + 1, 0);
        for (int i = 1; i <= n; i++) {
            tree[i] += 1;
            int size = i & -i;
            int parent = i + size;
            if (parent <= n) tree[parent] += tree[i];
        }
        return tree;
    }
};
