#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numEquivDominoPairs(vector<vector<int>>& dominoes) {
        vector<int> counts(100, 0);
        int total = 0;
        for (auto& d : dominoes) {
            int small = min(d[0], d[1]);
            int large = max(d[0], d[1]);
            int key = small * 10 + large;  // 2 and 5 become 25
            int before = counts[key];
            total += before;
            counts[key] = before + 1;
        }
        return total;
    }
};
