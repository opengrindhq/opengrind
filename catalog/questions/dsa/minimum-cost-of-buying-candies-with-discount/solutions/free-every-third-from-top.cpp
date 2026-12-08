#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(vector<int>& cost) {
        vector<int> ordered = cost;
        sort(ordered.begin(), ordered.end(), greater<int>());
        int total = 0;
        for (int i = 0; i < (int)ordered.size(); i++) {
            if (i % 3 != 2) {
                total += ordered[i];
            }
        }
        return total;
    }
};
