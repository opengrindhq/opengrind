#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmaller(vector<int>& nums) {
        const int OFFSET = 10001;  // maps values from -10^4 to 10^4 onto positions 1 to 20001
        const int SIZE = 20001;
        vector<int> tree(SIZE + 1, 0);  // Fenwick tree: how many values have been seen at each position
        vector<int> counts(nums.size(), 0);
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            int pos = nums[i] + OFFSET;
            int total = 0;
            for (int j = pos - 1; j > 0; j -= j & -j) {
                total += tree[j];
            }
            counts[i] = total;
            for (int j = pos; j <= SIZE; j += j & -j) {
                tree[j]++;
            }
        }
        return counts;
    }
};
