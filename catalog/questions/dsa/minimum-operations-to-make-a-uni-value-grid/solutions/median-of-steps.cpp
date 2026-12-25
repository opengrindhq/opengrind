#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<vector<int>>& grid, int x) {
        int remainder = grid[0][0] % x;
        vector<int> steps;
        for (const auto& row : grid) {
            for (int v : row) {
                int leftover = v % x;
                // A move never changes a remainder, so these two cells can't meet.
                if (leftover != remainder) return -1;
                steps.push_back(v / x);
            }
        }
        sort(steps.begin(), steps.end());
        int middle = steps.size() / 2;
        int target = steps[middle];
        int total = 0;
        for (int s : steps) {
            int moves = abs(s - target);
            total += moves;
        }
        return total;
    }
};
