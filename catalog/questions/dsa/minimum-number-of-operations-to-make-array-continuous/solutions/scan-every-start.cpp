#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        unordered_set<int> values(nums.begin(), nums.end());  // a repeat can't stay, so each value counts once
        int best = 0;
        // Try each value as the smallest one kept, and count every value inside the run that starts there.
        for (int low : values) {
            int high = low + n - 1;
            int kept = 0;
            for (int value : values) {
                if (low <= value && value <= high) kept++;
            }
            best = max(best, kept);
        }
        return n - best;
    }
};
