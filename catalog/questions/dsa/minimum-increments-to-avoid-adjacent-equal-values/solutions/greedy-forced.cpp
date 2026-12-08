#include <vector>
using namespace std;

class Solution {
public:
    int minIncrements(vector<int>& values) {
        int cost = 0;
        int prev = values[0];
        for (size_t i = 1; i < values.size(); i++) {
            int x = values[i];
            if (x == prev) {
                cost++;
                prev = x + 1;
            } else {
                prev = x;
            }
        }
        return cost;
    }
};
