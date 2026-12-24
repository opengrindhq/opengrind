#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findDifference(vector<int>& nums1, vector<int>& nums2) {
        unordered_set<int> first(nums1.begin(), nums1.end());  // each value once
        unordered_set<int> second(nums2.begin(), nums2.end());
        vector<int> only1, only2;
        for (int x : first) {
            bool inSecond = second.count(x) > 0;
            if (!inSecond) only1.push_back(x);
        }
        for (int y : second) {
            bool inFirst = first.count(y) > 0;
            if (!inFirst) only2.push_back(y);
        }
        return {only1, only2};
    }
};
