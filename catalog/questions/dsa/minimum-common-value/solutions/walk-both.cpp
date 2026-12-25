#include <vector>
using namespace std;

class Solution {
public:
    int getCommon(vector<int>& nums1, vector<int>& nums2) {
        size_t i = 0, j = 0;
        while (i < nums1.size() && j < nums2.size()) {
            int a = nums1[i], b = nums2[j];
            if (a == b) {
                return a;
            }
            // Both lists only go up, so the smaller value can't match anything left in the other list.
            if (a < b) {
                i++;
            } else {
                j++;
            }
        }
        return -1;
    }
};
