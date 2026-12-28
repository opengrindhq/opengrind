#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int stonePileResult(vector<int>& aliceValues, vector<int>& bobValues) {
        int n = aliceValues.size();
        vector<int> swings(n);
        for (int i = 0; i < n; i++) {
            int up = aliceValues[i];    // how the lead moves if Alice takes stone i
            int down = -bobValues[i];   // and how it moves if Bob does
            int swing = up - down;
            swings[i] = swing;
        }

        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return swings[x] > swings[y]; });
        long long lead = 0;  // Alice's points minus Bob's
        for (int turn = 0; turn < n; turn++) {
            int stone = order[turn];
            if (turn % 2 == 0) {
                lead += aliceValues[stone];
            } else {
                lead -= bobValues[stone];
            }
        }
        return (lead > 0) - (lead < 0);
    }
};
