#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minWalkingDistance(vector<int>& positions, int k) {
        vector<int> ordered = positions;
        sort(ordered.begin(), ordered.end());
        int best = INT_MAX;
        for (int i = k - 1; i < (int)ordered.size(); i++) {
            best = min(best, ordered[i] - ordered[i - k + 1]);
        }
        return best;
    }
};
