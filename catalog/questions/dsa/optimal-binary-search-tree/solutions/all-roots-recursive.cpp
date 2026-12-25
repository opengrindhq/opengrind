#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSearchCost(vector<int>& keys, vector<int>& freq) {
        int answer = bestCost(freq, 0, (int)keys.size() - 1);
        return answer;
    }

private:
    int bestCost(const vector<int>& freq, int i, int j) {
        // Cheapest tree for the keys at positions i through j.
        int weight = 0;
        for (int k = i; k <= j; k++) weight += freq[k];
        int cheapest = INT_MAX;
        for (int r = i; r <= j; r++) {
            // The key at r goes on top. A side with no keys costs 0.
            int left = r > i ? bestCost(freq, i, r - 1) : 0;
            int right = r < j ? bestCost(freq, r + 1, j) : 0;
            // Every count of the run is paid once here; the sides pay for the deeper levels.
            int total = weight + left + right;
            cheapest = min(cheapest, total);
        }
        int cost = cheapest;
        return cost;
    }
};
