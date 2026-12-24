#include <vector>
using namespace std;

class NumArray {
    int n;
    vector<int> nums;
    vector<int> tree;

    void add(int i, int delta) {
        for (; i <= n; i += i & -i) tree[i] += delta;
    }

    int prefix(int i) {
        int total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    }

public:
    NumArray(vector<int>& values) : n(values.size()), nums(values), tree(values.size() + 1, 0) {
        for (int i = 0; i < n; i++) add(i + 1, nums[i]);
    }

    void update(int index, int val) {
        int change = val - nums[index];
        add(index + 1, change);
        nums[index] = val;
    }

    int sumRange(int left, int right) {
        int upToRight = prefix(right + 1);
        int before = prefix(left);
        return upToRight - before;
    }
};
