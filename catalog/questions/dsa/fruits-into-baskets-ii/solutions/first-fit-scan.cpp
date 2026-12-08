#include <vector>
using namespace std;

class Solution {
public:
    int numOfUnplacedFruits(vector<int>& fruits, vector<int>& baskets) {
        vector<bool> taken(baskets.size(), false);
        int unplaced = 0;
        for (int fruit : fruits) {
            bool placed = false;
            for (size_t j = 0; j < baskets.size(); j++) {
                if (!taken[j] && baskets[j] >= fruit) {
                    taken[j] = true;
                    placed = true;
                    break;
                }
            }
            if (!placed) unplaced++;
        }
        return unplaced;
    }
};
