#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> sortPairs(vector<vector<int>>& pairs) {
        sort(pairs.begin(), pairs.end(), [](const vector<int>& a, const vector<int>& b) {
            int ta = a[0] + a[1], tb = b[0] + b[1];
            if (ta != tb) return ta < tb;
            return a[0] > b[0];
        });
        return pairs;
    }
};
