#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findDifference(vector<int>& nums1, vector<int>& nums2) {
        unordered_set<int> a(nums1.begin(), nums1.end());
        unordered_set<int> b(nums2.begin(), nums2.end());
        vector<int> only1, only2;
        for (int x : a)
            if (!b.count(x)) only1.push_back(x);
        for (int x : b)
            if (!a.count(x)) only2.push_back(x);
        return {only1, only2};
    }
};
