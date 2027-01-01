#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& nums1, vector<int>& nums2) {
        int best = 0;
        for (int i = 0; i < (int)nums1.size(); i++) {
            int farthest = -1; // no partner found yet
            for (int j = i; j < (int)nums2.size(); j++) {
                if (nums1[i] <= nums2[j]) farthest = j;
            }
            int distance = farthest - i;
            best = max(best, distance);
        }
        return best;
    }
};
