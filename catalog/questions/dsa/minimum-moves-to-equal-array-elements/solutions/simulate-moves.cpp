#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& input) {
        // The values can climb past 32 bits on the way.
        vector<long long> nums(input.begin(), input.end());
        int n = nums.size();
        int moves = 0;
        long long lowest = *min_element(nums.begin(), nums.end());
        vector<long long> gaps(n);  // how far each element is above the smallest
        for (int i = 0; i < n; i++) gaps[i] = nums[i] - lowest;
        while (*max_element(gaps.begin(), gaps.end()) > 0) {
            int skip = max_element(gaps.begin(), gaps.end()) - gaps.begin();
            for (int i = 0; i < n; i++) {
                if (i != skip) nums[i]++;
            }
            moves++;
            lowest = *min_element(nums.begin(), nums.end());
            for (int i = 0; i < n; i++) gaps[i] = nums[i] - lowest;
        }
        return moves;
    }
};
