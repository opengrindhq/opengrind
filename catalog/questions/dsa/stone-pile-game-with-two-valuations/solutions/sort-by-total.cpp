#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int stonePileResult(vector<int>& aliceValues, vector<int>& bobValues) {
        int n = aliceValues.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) {
            return aliceValues[x] + bobValues[x] > aliceValues[y] + bobValues[y];
        });
        long long difference = 0;
        for (int turn = 0; turn < n; turn++) {
            int i = order[turn];
            if (turn % 2 == 0) {
                difference += aliceValues[i];
            } else {
                difference -= bobValues[i];
            }
        }
        if (difference > 0) return 1;
        if (difference < 0) return -1;
        return 0;
    }
};
