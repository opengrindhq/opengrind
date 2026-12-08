#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLis(vector<int>& nums) {
        // ends[k] is the smallest value that can end a rising run of length k + 1.
        vector<int> ends;
        for (int x : nums) {
            auto it = lower_bound(ends.begin(), ends.end(), x);
            if (it == ends.end()) {
                ends.push_back(x);
            } else {
                *it = x;
            }
        }
        return (int)ends.size();
    }
};
