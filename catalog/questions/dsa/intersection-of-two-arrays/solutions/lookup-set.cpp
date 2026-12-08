#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersection(vector<int>& nums1, vector<int>& nums2) {
        unordered_set<int> inFirst(nums1.begin(), nums1.end());
        unordered_set<int> common;
        for (int x : nums2) {
            if (inFirst.count(x)) common.insert(x);
        }
        return vector<int>(common.begin(), common.end());
    }
};
