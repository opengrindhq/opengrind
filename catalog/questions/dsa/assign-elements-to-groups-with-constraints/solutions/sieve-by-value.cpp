#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignElements(vector<int>& groups, vector<int>& elements) {
        int limit = *max_element(groups.begin(), groups.end());
        int inf = (int)elements.size();
        vector<int> first(limit + 1, inf), best(limit + 1, inf);
        for (int j = 0; j < (int)elements.size(); j++) {
            int e = elements[j];
            if (e <= limit && first[e] == inf) first[e] = j;
        }
        for (int d = 1; d <= limit; d++) {
            if (first[d] == inf) continue;
            for (int s = d; s <= limit; s += d) best[s] = min(best[s], first[d]);
        }
        vector<int> out;
        out.reserve(groups.size());
        for (int g : groups) out.push_back(best[g] < inf ? best[g] : -1);
        return out;
    }
};
