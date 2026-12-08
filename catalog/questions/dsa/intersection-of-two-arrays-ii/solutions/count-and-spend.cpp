#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersect(vector<int>& nums1, vector<int>& nums2) {
        unordered_map<int, int> tally;
        for (int value : nums1) tally[value]++;
        vector<int> result;
        for (int value : nums2) {
            if (tally[value] > 0) {
                tally[value]--;
                result.push_back(value);
            }
        }
        return result;
    }
};
