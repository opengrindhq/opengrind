#include <vector>
using namespace std;

class Solution {
public:
    int getCommon(vector<int>& nums1, vector<int>& nums2) {
        int best = -1;
        for (int a : nums1) {
            for (int b : nums2) {
                if (a == b && (best == -1 || a < best)) {
                    best = a;
                }
            }
        }
        return best;
    }
};
