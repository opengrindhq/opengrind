#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums, int start, int goal) {
        vector<int> values = {start};
        // A shortest route starts a step from each value at most once, so 1001 rounds are enough.
        for (int count = 1; count <= 1001; count++) {
            vector<int> landed;
            unordered_set<int> seenThisRound;
            for (int x : values) {
                for (int num : nums) {
                    int moves[] = {x + num, x - num, x ^ num};
                    for (int y : moves) {
                        if (y == goal) return count;
                        if (y >= 0 && y <= 1000 && !seenThisRound.count(y)) {
                            seenThisRound.insert(y);
                            landed.push_back(y);
                        }
                    }
                }
            }
            values = landed;
        }
        return -1;
    }
};
