#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> mergeArrays(vector<vector<int>>& nums1, vector<vector<int>>& nums2) {
        vector<vector<int>> result;
        for (auto& pair1 : nums1) {
            int id1 = pair1[0], val1 = pair1[1];
            int total = val1;
            for (auto& pair2 : nums2) {
                int id2 = pair2[0], val2 = pair2[1];
                if (id2 == id1) total += val2;
            }
            result.push_back({id1, total});
        }
        for (auto& pair2 : nums2) {
            int id2 = pair2[0], val2 = pair2[1];
            bool missing = true;
            for (auto& pair1 : nums1) {
                if (pair1[0] == id2) {
                    missing = false;
                    break;
                }
            }
            if (missing) result.push_back({id2, val2});
        }
        sort(result.begin(), result.end());
        return result;
    }
};
