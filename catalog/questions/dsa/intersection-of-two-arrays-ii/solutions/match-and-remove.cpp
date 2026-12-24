#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersect(vector<int>& nums1, vector<int>& nums2) {
        vector<int> pool = nums2; // the copies nobody has matched yet
        vector<int> result;
        for (int value : nums1) {
            auto place = find(pool.begin(), pool.end(), value);
            if (place != pool.end()) {
                pool.erase(place); // used: it can't match another copy
                result.push_back(value);
            }
        }
        return result;
    }
};
