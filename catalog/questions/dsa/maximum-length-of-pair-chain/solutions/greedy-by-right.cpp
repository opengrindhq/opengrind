#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findLongestChain(vector<vector<int>>& pairs) {
        vector<vector<int>> sorted = pairs;
        sort(sorted.begin(), sorted.end(),
             [](const vector<int>& x, const vector<int>& y) { return x[1] < y[1]; });
        int chain = 0;
        int lastEnd = INT_MIN;
        for (const auto& p : sorted) {
            if (p[0] > lastEnd) {
                chain++;
                lastEnd = p[1];
            }
        }
        return chain;
    }
};
