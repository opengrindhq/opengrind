#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& values) {
        int ones = 0;
        for (int v : values) if (v == 1) ones++;
        int seen = 0, cost = 0;
        for (int v : values) {
            if (v == 0) continue;
            if (seen == ones) break;
            if (v == 2) cost++;
            seen++;
        }
        return cost;
    }
};
