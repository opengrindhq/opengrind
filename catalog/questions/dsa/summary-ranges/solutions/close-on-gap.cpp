#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> summaryRanges(vector<int>& nums) {
        vector<string> out;
        int start = 0;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            // Compare in 64 bits, so a gap across the whole int range cannot wrap.
            if (i + 1 == n || (long long)nums[i + 1] != (long long)nums[i] + 1) {
                int first = nums[start], last = nums[i];
                out.push_back(first == last ? to_string(first) : to_string(first) + "->" + to_string(last));
                start = i + 1;
            }
        }
        return out;
    }
};
