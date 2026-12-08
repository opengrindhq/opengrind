#include <algorithm>
#include <functional>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minSubsequence(vector<int>& nums) {
        int total = accumulate(nums.begin(), nums.end(), 0);
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end(), greater<int>());
        vector<int> picked;
        int running = 0;
        for (int value : ordered) {
            picked.push_back(value);
            running += value;
            if (running > total - running) {
                break;
            }
        }
        return picked;
    }
};
