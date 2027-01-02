#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums, int start, int goal) {
        unordered_map<int, int> steps = {{start, 0}};
        vector<int> queue = {start};
        for (size_t head = 0; head < queue.size(); head++) {
            int x = queue[head];
            int stepsHere = steps[x];
            int nextSteps = stepsHere + 1;
            for (int num : nums) {
                int moves[] = {x + num, x - num, x ^ num};
                for (int y : moves) {
                    // The goal is checked before the range: the last step may land outside 0 to 1000.
                    if (y == goal) return nextSteps;
                    if (y >= 0 && y <= 1000 && !steps.count(y)) {
                        steps[y] = nextSteps;
                        queue.push_back(y);
                    }
                }
            }
        }
        return -1;
    }
};
