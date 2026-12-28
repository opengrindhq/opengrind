#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultArray(vector<int>& nums) {
        // Each value is swapped for its position among the distinct values, so a Fenwick tree can index it.
        int n = nums.size();
        vector<int> vals = nums;
        sort(vals.begin(), vals.end());
        vals.erase(unique(vals.begin(), vals.end()), vals.end());
        int size = vals.size();
        auto rankOf = [&](int x) { return int(lower_bound(vals.begin(), vals.end(), x) - vals.begin()) + 1; };
        auto add = [&](vector<int>& tree, int block) {
            for (; block <= size; block += block & -block) tree[block]++;
        };
        auto countUpto = [&](const vector<int>& tree, int block) {
            int total = 0;
            for (; block > 0; block -= block & -block) total += tree[block];
            return total;
        };

        vector<int> arr1{nums[0]}, arr2{nums[1]};
        vector<int> tree1(size + 1, 0), tree2(size + 1, 0);
        add(tree1, rankOf(nums[0]));
        add(tree2, rankOf(nums[1]));
        for (int i = 2; i < n; i++) {
            int x = nums[i], r = rankOf(x);
            int upto1 = countUpto(tree1, r);  // values in arr1 at or below x
            int upto2 = countUpto(tree2, r);
            int big1 = (int)arr1.size() - upto1;
            int big2 = (int)arr2.size() - upto2;
            if (big1 > big2 || (big1 == big2 && arr1.size() <= arr2.size())) {
                arr1.push_back(x);
                add(tree1, r);
            } else {
                arr2.push_back(x);
                add(tree2, r);
            }
        }
        arr1.insert(arr1.end(), arr2.begin(), arr2.end());
        return arr1;
    }
};
