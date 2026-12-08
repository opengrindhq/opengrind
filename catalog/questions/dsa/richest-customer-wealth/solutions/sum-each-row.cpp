#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumWealth(vector<vector<int>>& accounts) {
        int best = 0;
        for (const auto& row : accounts) {
            int total = 0;
            for (int balance : row) {
                total += balance;
            }
            best = max(best, total);
        }
        return best;
    }
};
