#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int reductionOperations(vector<int>& nums) {
        vector<int> ordered(nums);
        sort(ordered.begin(), ordered.end());
        // A number makes one move for each different value below it, and that count is its level.
        long long moves = 0;
        int level = 0;
        for (size_t i = 1; i < ordered.size(); i++) {
            if (ordered[i] != ordered[i - 1]) {
                level++;
            }
            moves += level;
        }
        return (int)moves;
    }
};
