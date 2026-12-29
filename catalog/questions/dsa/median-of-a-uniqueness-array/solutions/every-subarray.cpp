#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int medianOfUniquenessArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> counts;
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            for (int end = start; end < n; end++) {
                seen.insert(nums[end]);
                counts.push_back(seen.size());
            }
        }
        vector<int> ordered = counts;
        sort(ordered.begin(), ordered.end());
        // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
        size_t place = (ordered.size() - 1) / 2 + 1;
        return ordered[place - 1];
    }
};
