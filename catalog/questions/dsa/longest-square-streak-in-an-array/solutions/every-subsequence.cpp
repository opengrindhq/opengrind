#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSquareStreak(vector<int>& nums) {
        int n = nums.size();
        int best = -1;
        // Each bit of picked says whether one value of the list is in the group.
        for (long long picked = 1; picked < (1LL << n); picked++) {
            vector<long long> values;
            for (int i = 0; i < n; i++) {
                if (picked >> i & 1) values.push_back(nums[i]);
            }
            int size = values.size();
            if (size < 2) continue;
            sort(values.begin(), values.end());
            bool works = true;
            for (int k = 0; k + 1 < size; k++) {
                long long square = values[k] * values[k];
                if (values[k + 1] != square) works = false;
            }
            if (works) best = max(best, size);
        }
        return best;
    }
};
