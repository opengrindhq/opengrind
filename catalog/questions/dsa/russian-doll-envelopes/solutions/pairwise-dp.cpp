#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEnvelopes(vector<vector<int>>& envelopes) {
        vector<vector<int>> ordered = envelopes;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& a, const vector<int>& b) {
            if (a[0] != b[0]) return a[0] < b[0];
            return a[1] > b[1];
        });
        int n = (int)ordered.size();
        // best[i] is the size of the largest nest whose outermost envelope is ordered[i].
        vector<int> best(n, 0);
        for (int i = 0; i < n; i++) {
            int w = ordered[i][0], h = ordered[i][1];
            int inside = 0;  // the largest nest that fits inside this envelope
            for (int j = 0; j < i; j++) {
                if (ordered[j][0] < w && ordered[j][1] < h) {
                    inside = max(inside, best[j]);
                }
            }
            best[i] = inside + 1;
        }
        return *max_element(best.begin(), best.end());
    }
};
