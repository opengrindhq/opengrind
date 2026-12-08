#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int reductionOperations(vector<int>& nums) {
        vector<int> ordered(nums);
        sort(ordered.begin(), ordered.end());
        // Each value must step down through every distinct value below it, one level at a time.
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
