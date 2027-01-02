#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k) {
        int total = 0;
        vector<bool> present(101, false);
        for (int a : nums) {
            present[a] = true;
            if (a == k) total++;
        }
        int bestGain = 0;
        for (int v = 1; v <= 100; v++) {
            if (!present[v] || v == k) continue;
            // Score +1 for each copy of v, -1 for each copy of k, and find the best run.
            int current = 0;
            for (int i = 0; i < (int)nums.size(); i++) {
                int a = nums[i];
                if (a == v) {
                    current++;
                    bestGain = max(bestGain, current);
                } else if (a == k && current > 0) {
                    current--;
                }
            }
        }
        return total + bestGain;
    }
};
