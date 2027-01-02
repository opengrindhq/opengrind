#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistinctColours(vector<int>& colours, int k) {
        int best = 0;
        for (int start = 0; start + k <= (int)colours.size(); start++) {
            unordered_set<int> seen;  // the different colours in this run
            int spare = -1;  // a ball whose colour the run already has
            for (int i = start; i < start + k; i++) {
                if (seen.count(colours[i])) spare = i;
                else seen.insert(colours[i]);
            }
            int reach = (int)seen.size();
            if (spare >= 0) reach++;  // repaint the spare ball in a new colour
            best = max(best, reach);
        }
        return best;
    }
};
