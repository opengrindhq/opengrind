#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctAverages(vector<int>& nums) {
        int n = nums.size();
        vector<bool> taken(n, false);
        unordered_set<double> averages;
        for (int count = 0; count < n / 2; count++) {
            int lowAt = -1, highAt = -1;
            for (int i = 0; i < n; i++) {
                if (taken[i]) continue;
                if (lowAt < 0 || nums[i] < nums[lowAt]) lowAt = i;
                // A tie goes to the later position, so equal values still give two positions.
                if (highAt < 0 || nums[i] >= nums[highAt]) highAt = i;
            }
            int low = nums[lowAt], high = nums[highAt];
            taken[lowAt] = taken[highAt] = true;
            double average = (low + high) / 2.0;
            averages.insert(average);
        }
        return averages.size();
    }
};
