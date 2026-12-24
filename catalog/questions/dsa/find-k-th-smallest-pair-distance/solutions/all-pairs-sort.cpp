#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestDistancePair(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> gaps;
        for (int i = 0; i < n; i++) {
            int first = nums[i];
            for (int j = i + 1; j < n; j++) gaps.push_back(abs(first - nums[j]));
        }
        vector<int> ordered = gaps;
        sort(ordered.begin(), ordered.end());
        int position = k - 1;  // places count from 1, positions from 0
        return ordered[position];
    }
};
