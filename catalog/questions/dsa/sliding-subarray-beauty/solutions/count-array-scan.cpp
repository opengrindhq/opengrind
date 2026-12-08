#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSubarrayBeauty(vector<int>& nums, int k, int x) {
        vector<int> tally(101, 0);
        vector<int> beauties;
        for (int i = 0; i < (int)nums.size(); i++) {
            tally[nums[i] + 50]++;
            if (i >= k) tally[nums[i - k] + 50]--;
            if (i >= k - 1) {
                int beauty = 0, running = 0;
                for (int index = 0; index < 50; index++) {  // the negative values, -50 up to -1
                    running += tally[index];
                    if (running >= x) {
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
