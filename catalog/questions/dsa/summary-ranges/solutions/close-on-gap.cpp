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
            int first = nums[start], last = nums[i];
            // 64 bits, because one more than the largest int does not fit in an int.
            long long wanted = (long long)last + 1;
            if (i + 1 == n || nums[i + 1] != wanted) {
                out.push_back(first == last ? to_string(first) : to_string(first) + "->" + to_string(last));
                start = i + 1;
            }
        }
        return out;
    }
};
