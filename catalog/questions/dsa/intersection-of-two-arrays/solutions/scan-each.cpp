#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersection(vector<int>& nums1, vector<int>& nums2) {
        vector<int> result;
        for (int x : nums1) {
            // An earlier copy of x may already be in the answer.
            if (find(result.begin(), result.end(), x) != result.end()) continue;
            for (int y : nums2) {
                if (y == x) {
                    result.push_back(x);
                    break;
                }
            }
        }
        return result;
    }
};
