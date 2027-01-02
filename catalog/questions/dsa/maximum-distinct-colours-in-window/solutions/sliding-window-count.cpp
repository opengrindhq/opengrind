#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistinctColours(vector<int>& colours, int k) {
        unordered_map<int, int> counts;  // each colour in the run -> how many balls have it
        int best = 0;
        for (int i = 0; i < (int)colours.size(); i++) {
            int colour = colours[i];
            counts[colour]++;
            if (i >= k) {
                int gone = i - k;  // the ball that leaves the run
                int old = colours[gone];
                if (--counts[old] == 0) counts.erase(old);  // the last ball of this colour left
            }
            if (i >= k - 1) {
                int distinct = (int)counts.size();
                int reach = min(k, distinct + 1);
                best = max(best, reach);
            }
        }
        return best;
    }
};
