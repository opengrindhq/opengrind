#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countGreater(vector<int>& counts, int k) {
        vector<int> ordered = counts;
        sort(ordered.begin(), ordered.end());
        int total = 0;
        for (int i = (int)ordered.size() - 1; i >= 0; i--) {
            int c = ordered[i];
            if (c <= k) break;
            total++;
        }
        return total;
    }
};
