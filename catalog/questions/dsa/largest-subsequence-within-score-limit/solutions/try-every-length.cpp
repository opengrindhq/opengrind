#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestWithinLimit(vector<int>& values, int limit) {
        int n = (int)values.size();
        // From the longest down: the first length that fits is the largest that does.
        for (int length = n; length > 0; length--) {
            // What each position costs when this many are chosen.
            vector<long long> costs(n);
            for (int i = 0; i < n; i++) {
                costs[i] = (long long)length * (i + 1) + values[i];
            }
            vector<long long> cheapest = costs;
            sort(cheapest.begin(), cheapest.end());
            cheapest.resize(length);
            long long total = 0;
            for (long long cost : cheapest) {
                total += cost;
            }
            if (total <= limit) {
                return length;
            }
        }
        return 0;
    }
};
