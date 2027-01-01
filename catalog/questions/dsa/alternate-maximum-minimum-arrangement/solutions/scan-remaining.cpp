#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeAlternate(vector<int>& arr) {
        vector<int> pool = arr;  // the values not placed yet
        vector<int> out;
        bool takeMax = true;
        while (!pool.empty()) {
            int pick = 0;
            for (int i = 1; i < (int)pool.size(); i++) {
                bool better = takeMax ? pool[i] > pool[pick] : pool[i] < pool[pick];
                if (better) pick = i;
            }
            int value = pool[pick];
            pool.erase(pool.begin() + pick);
            out.push_back(value);
            takeMax = !takeMax;
        }
        return out;
    }
};
