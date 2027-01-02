#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long getMaxFunctionValue(vector<int>& receiver, long long k) {
        int n = receiver.size();
        long long best = 0;
        for (int start = 0; start < n; start++) {
            int player = start;
            long long total = start;  // the starting player holds the ball first
            for (long long step = 1; step <= k; step++) {
                int passer = player;
                player = receiver[passer];
                total += player;
            }
            best = max(best, total);
        }
        return best;
    }
};
