#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lastVisitedIntegers(vector<int>& nums) {
        vector<int> ans;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] != -1) {
                continue;
            }
            int start = i;  // where this run of -1s begins
            while (start > 0 && nums[start - 1] == -1) {
                start--;
            }
            int k = i - start + 1;

            int found = 0;  // positives met on the way back
            int j = start;
            while (j > 0 && found < k) {
                j--;
                if (nums[j] != -1) {
                    found++;
                }
            }
            int answer = found == k ? nums[j] : -1;
            ans.push_back(answer);
        }
        return ans;
    }
};
