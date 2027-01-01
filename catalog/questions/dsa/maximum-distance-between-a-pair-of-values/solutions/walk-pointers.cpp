#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& nums1, vector<int>& nums2) {
        int best = 0, j = 0;
        int m = nums2.size();
        for (int i = 0; i < (int)nums1.size(); i++) {
            int start = max(j, i); // every value before j is big enough
            j = start;
            while (j < m && nums2[j] >= nums1[i]) j++;
            int distance = j - 1 - i; // j stopped one past the farthest partner
            best = max(best, distance);
        }
        return best;
    }
};
