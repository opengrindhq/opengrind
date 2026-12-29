#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int bestDishType(vector<int>& dishes) {
        unordered_map<int, int> counts;
        int run = 0;
        for (size_t i = 0; i < dishes.size(); i++) {
            int dish = dishes[i];
            // A dish continues a run when it matches its left neighbour.
            run = (i > 0 && dishes[i - 1] == dish) ? run + 1 : 1;
            // In each run, the 1st, 3rd, 5th... dish can be picked.
            if (run % 2 == 1) counts[dish]++;
        }

        int best = -1, bestCount = -1;
        for (const auto& entry : counts) {
            int kind = entry.first, count = entry.second;
            // More picks win. On a tie, the smaller type wins.
            if (count > bestCount || (count == bestCount && kind < best)) {
                best = kind;
                bestCount = count;
            }
        }
        return best;
    }
};
