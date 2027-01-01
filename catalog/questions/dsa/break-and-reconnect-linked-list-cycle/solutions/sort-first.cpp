#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int relinkCycle(vector<int>& values, int entry) {
        int ref = values[entry];
        vector<int> ordered = values;
        sort(ordered.begin(), ordered.end());
        int best = -1;
        for (int i = 0; i < (int)ordered.size(); i++) {
            int v = ordered[i];
            if (v > ref) {
                best = (int)(find(values.begin(), values.end(), v) - values.begin());
                break;
            }
        }
        return best;
    }
};
