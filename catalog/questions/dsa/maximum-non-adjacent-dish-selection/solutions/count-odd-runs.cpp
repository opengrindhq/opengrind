#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int bestDishType(vector<int>& dishes) {
        map<int, int> counts;
        int run = 0;
        for (size_t i = 0; i < dishes.size(); i++) {
            run = (i > 0 && dishes[i - 1] == dishes[i]) ? run + 1 : 1;
            if (run % 2 == 1) counts[dishes[i]]++;
        }
        int best = -1, bestCount = -1;
        for (const auto& entry : counts) {
            if (entry.second > bestCount) {
                best = entry.first;
                bestCount = entry.second;
            }
        }
        return best;
    }
};
