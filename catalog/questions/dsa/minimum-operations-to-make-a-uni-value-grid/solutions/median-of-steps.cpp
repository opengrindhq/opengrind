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
                if (v % x != remainder) return -1;
                steps.push_back(v / x);
            }
        }
        sort(steps.begin(), steps.end());
        int middle = steps[steps.size() / 2];
        long long total = 0;
        for (int s : steps) total += abs(s - middle);
        return (int)total;
    }
};
