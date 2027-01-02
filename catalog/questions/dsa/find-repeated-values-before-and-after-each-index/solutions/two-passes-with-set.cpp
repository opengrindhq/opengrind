#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> repeatFlags(vector<int>& nums) {
        int n = nums.size();
        string after(n, '0'), before(n, '0');
        unordered_set<int> later;
        for (int i = n - 1; i >= 0; i--) {
            if (later.count(nums[i])) after[i] = '1';
            later.insert(nums[i]);
        }
        unordered_set<int> earlier;
        for (int j = 0; j < n; j++) {
            if (earlier.count(nums[j])) before[j] = '1';
            earlier.insert(nums[j]);
        }
        return {after, before};
    }
};
