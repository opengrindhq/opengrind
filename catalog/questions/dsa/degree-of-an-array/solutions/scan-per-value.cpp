#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findShortestSubArray(vector<int>& nums) {
        unordered_set<int> values(nums.begin(), nums.end());
        int top = 0;
        for (int x : values) {
            top = max(top, (int)count(nums.begin(), nums.end(), x));
        }
        int best = nums.size();
        for (int value : values) {
            int copies = count(nums.begin(), nums.end(), value);
            if (copies == top) {
                int first = 0;
                while (nums[first] != value) first++;
                int last = (int)nums.size() - 1;
                while (nums[last] != value) last--;
                int length = last - first + 1;
                best = min(best, length);
            }
        }
        return best;
    }
};
