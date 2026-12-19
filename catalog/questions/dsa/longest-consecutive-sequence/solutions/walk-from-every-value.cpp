#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestConsecutive(vector<int>& nums) {
        unordered_set<int> present(nums.begin(), nums.end()); // every value, once
        int best = 0;
        for (int value : present) {
            int length = 1;
            int after = value + 1;
            while (present.count(after)) {
                length++;
                after++;
            }
            best = max(best, length);
        }
        return best;
    }
};
