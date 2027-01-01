#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfPairs(vector<int>& nums1, vector<int>& nums2, int diff) {
        vector<int> ordered;  // the gaps of the earlier positions, kept sorted
        long long count = 0;
        for (size_t j = 0; j < nums1.size(); j++) {
            int gap = nums1[j] - nums2[j];
            int bound = gap + diff;
            // How many earlier gaps are at most the bound.
            int fits = upper_bound(ordered.begin(), ordered.end(), bound) - ordered.begin();
            count += fits;
            auto place = upper_bound(ordered.begin(), ordered.end(), gap);
            ordered.insert(place, gap);
        }
        return count;
    }
};
