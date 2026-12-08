#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestGoodNumber(vector<int>& fronts, vector<int>& backs) {
        int n = fronts.size();
        // A number printed on both sides of one card faces up whatever we do, so it can never be good.
        unordered_set<int> stuck;
        for (int i = 0; i < n; i++)
            if (fronts[i] == backs[i]) stuck.insert(fronts[i]);

        int best = 0;
        for (int i = 0; i < n; i++)
            for (int v : {fronts[i], backs[i]})
                if (!stuck.count(v) && (best == 0 || v < best)) best = v;
        return best;
    }
};
