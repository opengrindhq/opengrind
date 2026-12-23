#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersection(vector<int>& nums1, vector<int>& nums2) {
        unordered_set<int> first(nums1.begin(), nums1.end()); // every value of nums1, once
        unordered_set<int> common; // a set, so a repeat in nums2 adds nothing
        for (int y : nums2) {
            bool shared = first.count(y) > 0;
            if (shared) common.insert(y);
        }
        return vector<int>(common.begin(), common.end());
    }
};
