#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfPairs(vector<int>& nums1, vector<int>& nums2, int diff) {
        const int n = nums1.size();
        long long count = 0;
        for (int i = 0; i < n; i++) {
            int earlier = nums1[i] - nums2[i];
            for (int j = i + 1; j < n; j++) {
                int later = nums1[j] - nums2[j];
                int result = earlier - later;
                if (result <= diff) count++;
            }
        }
        return count;
    }
};
