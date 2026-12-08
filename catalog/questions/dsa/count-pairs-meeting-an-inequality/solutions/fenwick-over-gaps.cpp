#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfPairs(vector<int>& nums1, vector<int>& nums2, int diff) {
        const int offset = 20001;
        const int size = 40001;
        vector<int> tree(size + 1, 0);
        long long count = 0;
        for (size_t p = 0; p < nums1.size(); p++) {
            int gap = nums1[p] - nums2[p];
            int bound = min(gap + diff, 20000);
            if (bound >= -20000) {
                for (int i = bound + offset; i > 0; i -= i & -i) count += tree[i];
            }
            for (int i = gap + offset; i <= size; i += i & -i) tree[i]++;
        }
        return count;
    }
};
