#include <vector>
using namespace std;

class Solution {
public:
    int xorAllNums(vector<int>& nums1, vector<int>& nums2) {
        int result = 0;
        for (int a : nums1) {
            for (int b : nums2) result ^= a ^ b;
        }
        return result;
    }
};
