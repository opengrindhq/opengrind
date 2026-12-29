#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, vector<int>& numsDivide) {
        // Smallest value first: to keep a value as the smallest one, everything before it must be deleted.
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int deleted = 0;
        for (int value : ordered) {
            size_t passed = 0;
            for (int target : numsDivide) {
                int left = target % value;
                if (left != 0) break;
                passed++;
            }
            if (passed == numsDivide.size()) return deleted;
            deleted++;
        }
        return -1;
    }
};
