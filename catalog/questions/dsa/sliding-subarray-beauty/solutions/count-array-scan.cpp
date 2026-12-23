#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSubarrayBeauty(vector<int>& nums, int k, int x) {
        // tally[v + 50] counts the values equal to v in the current run, for v from -50 to 50.
        vector<int> tally(101, 0);
        vector<int> beauties;
        for (int i = 0; i < (int)nums.size(); i++) {
            int start = max(0, i - k + 1);  // the run is nums[start..i]
            int entering = nums[i];
            tally[entering + 50]++;
            if (i >= k) {
                int leaving = nums[start - 1];
                tally[leaving + 50]--;
            }
            if (i >= k - 1) {
                int beauty = 0, total = 0;
                for (int index = 0; index < 50; index++) {  // the negative values, -50 up to -1
                    total += tally[index];
                    if (total >= x) {
                        beauty = index - 50;
                        break;
                    }
                }
                beauties.push_back(beauty);
            }
        }
        return beauties;
    }
};
