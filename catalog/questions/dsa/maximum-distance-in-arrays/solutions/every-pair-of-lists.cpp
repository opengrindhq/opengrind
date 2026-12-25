#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& arrays) {
        int best = 0;
        int m = arrays.size();
        for (int i = 0; i < m; i++) {
            const vector<int>& a = arrays[i];
            for (int j = i + 1; j < m; j++) {
                const vector<int>& b = arrays[j];
                // Both lists are sorted, so the farthest pair is one list's last value and the other's first.
                int oneWay = abs(a.back() - b[0]);
                int otherWay = abs(b.back() - a[0]);
                best = max(best, max(oneWay, otherWay));
            }
        }
        return best;
    }
};
