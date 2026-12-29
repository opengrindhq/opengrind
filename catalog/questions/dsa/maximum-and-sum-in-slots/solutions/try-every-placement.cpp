#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<int> count;  // how many numbers each slot holds

    // The best final score when the numbers before i are placed and have scored total.
    int place(const vector<int>& nums, int i, int total) {
        if (i == (int)nums.size()) return total;
        int x = nums[i];
        int best = -1;
        for (int slot = 1; slot < (int)count.size(); slot++) {
            if (count[slot] < 2) {
                int gain = x & slot;
                count[slot] += 1;
                best = max(best, place(nums, i + 1, total + gain));
                count[slot] -= 1;
            }
        }
        return best;
    }

public:
    int maxAndSum(vector<int>& nums, int numSlots) {
        count.assign(numSlots + 1, 0);
        return place(nums, 0, 0);
    }
};
