#include <vector>
using namespace std;

class Solution {
public:
    int numOfUnplacedFruits(vector<int>& fruits, vector<int>& baskets) {
        vector<bool> taken(baskets.size(), false);
        int unplaced = 0;
        for (int i = 0; i < (int)fruits.size(); i++) {
            int fruit = fruits[i];
            vector<int> options;
            for (int j = 0; j < (int)baskets.size(); j++) {
                int capacity = baskets[j];
                if (!taken[j] && capacity >= fruit) options.push_back(j);
            }
            if (!options.empty()) {
                int chosen = options[0];
                taken[chosen] = true;
            } else {
                unplaced++;
            }
        }
        return unplaced;
    }
};
