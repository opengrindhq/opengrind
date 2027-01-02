#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sizeGapAfterEdges(int n, vector<vector<int>>& edges) {
        vector<int> group(n);
        for (int i = 0; i < n; i++) group[i] = i;
        vector<int> result;
        for (auto& e : edges) {
            int kept = group[e[0]], old = group[e[1]];
            if (kept != old) {
                for (int city = 0; city < n; city++) {
                    if (group[city] == old) group[city] = kept;
                }
            }
            // Count every group again from the labels.
            vector<int> sizes(n, 0);
            for (int city = 0; city < n; city++) sizes[group[city]]++;
            int even = 0, odd = 0;
            for (int count : sizes) {
                if (count >= 2) {
                    if (count % 2 == 0) even++; else odd++;
                }
            }
            int gap = abs(even - odd);
            result.push_back(gap);
        }
        return result;
    }
};
