#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int leastScore(vector<int>& values) {
        vector<int> ordered = values;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        return min({ordered[n - 3] - ordered[0], ordered[n - 2] - ordered[1], ordered[n - 1] - ordered[2]});
    }
};
