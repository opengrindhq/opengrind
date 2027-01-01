#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int addedInteger(vector<int>& nums1, vector<int>& nums2) {
        vector<int> target = nums2;
        sort(target.begin(), target.end());
        for (int value : nums2) {
            int x = value - nums1[0];  // the shift that turns nums1[0] into this value
            vector<int> shifted;
            for (int number : nums1) shifted.push_back(number + x);
            sort(shifted.begin(), shifted.end());
            if (shifted == target) return x;
        }
        return 0;  // never reached: the input always has an answer
    }
};
