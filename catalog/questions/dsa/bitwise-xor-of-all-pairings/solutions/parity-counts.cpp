#include <vector>
using namespace std;

class Solution {
public:
    int xorAllNums(vector<int>& nums1, vector<int>& nums2) {
        int result = 0;
        // Each number of nums1 has one copy for each number of nums2. Two copies cancel, so one stays only if that count is odd.
        if (nums2.size() % 2 == 1) {
            for (int a : nums1) result ^= a;
        }
        // A number of nums2 has one copy for each number of nums1.
        if (nums1.size() % 2 == 1) {
            for (int b : nums2) result ^= b;
        }
        return result;
    }
};
