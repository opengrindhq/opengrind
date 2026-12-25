#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfitAssignment(vector<int>& difficulty, vector<int>& profit, vector<int>& worker) {
        int total = 0;
        for (int ability : worker) {
            int best = 0;
            for (int i = 0; i < (int)difficulty.size(); i++) {
                if (difficulty[i] <= ability) best = max(best, profit[i]);
            }
            total += best;
        }
        return total;
    }
};
