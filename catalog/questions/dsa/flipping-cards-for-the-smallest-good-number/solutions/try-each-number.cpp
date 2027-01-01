#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestGoodNumber(vector<int>& fronts, vector<int>& backs) {
        int n = fronts.size();
        vector<int> up(n);
        int best = 0;
        for (int i = 0; i < n; i++)
            for (int v : {fronts[i], backs[i]}) {
                // Lay every card that has v with v face down, and read what faces up.
                for (int k = 0; k < n; k++) up[k] = fronts[k] == v ? backs[k] : fronts[k];
                bool showing = find(up.begin(), up.end(), v) != up.end();
                if (!showing && (best == 0 || v < best)) best = v;
            }
        return best;
    }
};
