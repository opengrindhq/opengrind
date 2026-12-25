#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& flowers) {
        vector<int> types(flowers);
        sort(types.begin(), types.end());
        int purchases = 0;
        size_t i = 0;
        while (i < types.size()) {
            purchases++;
            int bought = types[i];
            int reach = bought + 4;
            while (i < types.size() && types[i] <= reach) i++;
        }
        return purchases;
    }
};
