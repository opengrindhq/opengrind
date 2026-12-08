#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistinctColours(vector<int>& colours, int k) {
        unordered_map<int, int> counts;
        int best = 0;
        for (int i = 0; i < (int)colours.size(); i++) {
            counts[colours[i]]++;
            if (i >= k) {
                int old = colours[i - k];
                if (--counts[old] == 0) counts.erase(old);
            }
            if (i >= k - 1) best = max(best, min(k, (int)counts.size() + 1));
        }
        return best;
    }
};
