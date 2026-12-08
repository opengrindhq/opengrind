#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fittestRows(vector<vector<int>>& oxygen) {
        int best = -1;
        vector<int> rows;
        for (int i = 0; i < (int)oxygen.size(); i++) {
            int total = 0;
            for (int v : oxygen[i]) {
                if (v >= 1 && v <= 100) total += v;
            }
            int avg = (total + 1) / 3;
            if (avg > best) {
                best = avg;
                rows.assign(1, i);
            } else if (avg == best) {
                rows.push_back(i);
            }
        }
        if (best < 70) return {};
        return rows;
    }
};
