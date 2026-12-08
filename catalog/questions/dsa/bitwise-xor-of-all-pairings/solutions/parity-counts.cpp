#include <vector>
using namespace std;

class Solution {
public:
    int xorAllNums(vector<int>& nums1, vector<int>& nums2) {
        int result = 0;
        if (nums2.size() % 2 == 1) {
            for (int a : nums1) result ^= a;
        }
        if (nums1.size() % 2 == 1) {
            for (int b : nums2) result ^= b;
        }
        return result;
    }
};
