#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kWeakestRows(vector<vector<int>>& mat, int k) {
        vector<pair<int, int>> keys;
        for (int i = 0; i < (int)mat.size(); i++) {
            int guards = 0;
            for (int cell : mat[i]) guards += cell;
            keys.push_back({guards, i});  // the guard count first, the row index for ties
        }
        vector<pair<int, int>> ranked = keys;
        sort(ranked.begin(), ranked.end());
        vector<int> weakest;
        for (int place = 0; place < k; place++) weakest.push_back(ranked[place].second);
        return weakest;
    }
};
