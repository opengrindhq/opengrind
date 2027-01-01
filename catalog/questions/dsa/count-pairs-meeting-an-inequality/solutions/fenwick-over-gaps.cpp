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
        for (size_t j = 0; j < nums1.size(); j++) {
            int gap = nums1[j] - nums2[j];
            int bound = min(gap + diff, 20000);
            if (bound >= -20000) {
                for (int block = bound + offset; block > 0; block -= block & -block) count += tree[block];
            }
            for (int block = gap + offset; block <= size; block += block & -block) tree[block]++;
        }
        return count;
    }
};
