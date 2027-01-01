#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignElements(vector<int>& groups, vector<int>& elements) {
        int limit = *max_element(groups.begin(), groups.end());
        // inf is one past the last index, so it means "no element"
        int inf = (int)elements.size();
        // first[v]: the smallest index of an element with value v
        vector<int> first(limit + 1, inf);
        // best[s]: the smallest index of an element that divides group size s
        vector<int> best(limit + 1, inf);
        for (int j = 0; j < (int)elements.size(); j++) {
            int e = elements[j];
            if (e <= limit && first[e] == inf) first[e] = j;
        }
        for (int d = 1; d <= limit; d++) {
            int index = first[d];
            if (index == inf) continue;
            for (int s = d; s <= limit; s += d) best[s] = min(best[s], index);
        }
        vector<int> out;
        out.reserve(groups.size());
        for (int g : groups) out.push_back(best[g] < inf ? best[g] : -1);
        return out;
    }
};
