#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getSubarrayBeauty(vector<int>& nums, int k, int x) {
        vector<int> beauties;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            vector<int> negatives;
            for (int i = start; i < start + k; i++) {
                if (nums[i] < 0) negatives.push_back(nums[i]);
            }
            sort(negatives.begin(), negatives.end());
            int count = negatives.size();
            int beauty = count >= x ? negatives[x - 1] : 0;
            beauties.push_back(beauty);
        }
        return beauties;
    }
};
