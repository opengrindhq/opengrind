#include <vector>
using namespace std;

class Solution {
public:
    int numOfUnplacedFruits(vector<int>& fruits, vector<int>& baskets) {
        vector<bool> taken(baskets.size(), false);
        int unplaced = 0;
        for (int i = 0; i < (int)fruits.size(); i++) {
            int fruit = fruits[i];
            bool placed = false;
            for (int j = 0; j < (int)baskets.size(); j++) {
                int capacity = baskets[j];
                bool free = !taken[j];
                bool fits = capacity >= fruit;
                if (free && fits) {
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
