#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
    vector<int> jumpLengths(const vector<int>& trip) {
        vector<int> jumps;
        for (int k = 1; k < (int)trip.size(); k++) jumps.push_back(trip[k] - trip[k - 1]);
        return jumps;
    }

public:
    int maxJump(vector<int>& stones) {
        int middle = (int)stones.size() - 2;  // the stones between the first and the last
        int best = stones.back() - stones[0];  // no jump can be longer
        // Each bit of `split` sends one middle stone to the trip out (1) or the trip back (0).
        double splits = pow(2.0, middle);
        for (long long split = 0; split < splits; split++) {
            vector<int> out = {stones[0]}, back = {stones[0]};
            for (int i = 0; i < middle; i++) {
                if (i < 63 && (split >> i) % 2 == 1) {
                    out.push_back(stones[i + 1]);
                } else {
                    back.push_back(stones[i + 1]);
                }
            }
            out.push_back(stones.back());
            back.push_back(stones.back());
            vector<int> outJumps = jumpLengths(out);
            vector<int> backJumps = jumpLengths(back);
            int cost = max(*max_element(outJumps.begin(), outJumps.end()),
                           *max_element(backJumps.begin(), backJumps.end()));
            best = min(best, cost);
        }
        return best;
    }
};
