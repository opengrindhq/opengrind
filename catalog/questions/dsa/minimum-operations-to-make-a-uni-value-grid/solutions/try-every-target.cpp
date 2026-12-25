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
        int low = *min_element(steps.begin(), steps.end());
        int high = *max_element(steps.begin(), steps.end());
        vector<int> needs(steps.size());
        int best = -1;
        for (int target = low; target <= high; target++) {
            int total = 0;
            for (size_t i = 0; i < steps.size(); i++) {
                needs[i] = abs(steps[i] - target);
                total += needs[i];
            }
            if (best == -1 || total < best) best = total;
        }
        return best;
    }
};
