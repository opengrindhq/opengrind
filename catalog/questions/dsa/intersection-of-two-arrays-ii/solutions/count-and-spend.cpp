#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> intersect(vector<int>& nums1, vector<int>& nums2) {
        unordered_map<int, int> tally; // value -> copies left
        for (int value : nums1) tally[value]++;
        vector<int> result;
        for (int value : nums2) {
            auto entry = tally.find(value); // tally[value] would add an entry for a missing value
            int left = entry == tally.end() ? 0 : entry->second;
            if (left > 0) {
                entry->second = left - 1; // this copy is matched
                result.push_back(value);
            }
        }
        return result;
    }
};
