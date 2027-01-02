#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<int> picked;  // positions in nums of the chosen numbers
    int largest;
    int smallest;

    void measure(const vector<int>& nums, int slot) {
        vector<int> group;
        for (int i : picked) group.push_back(nums[i]);
        sort(group.begin(), group.end());
        int median = group[slot];
        largest = max(largest, median);
        smallest = min(smallest, median);
    }

    void choose(const vector<int>& nums, int k, int slot, int start) {
        if ((int)picked.size() == k) {
            measure(nums, slot);
            return;
        }
        int n = nums.size();
        int need = k - (int)picked.size();
        for (int i = start; i <= n - need; i++) {  // leave enough numbers to finish the group
            picked.push_back(i);
            choose(nums, k, slot, i + 1);
            picked.pop_back();
        }
    }

public:
    vector<int> extremeMedians(vector<int>& nums, int k) {
        int slot = (k - 1) / 2;  // where the median sits in a sorted group, counting from 0
        picked.clear();
        largest = -1000000000;
        smallest = 1000000000;
        choose(nums, k, slot, 0);
        return {largest, smallest};
    }
};
