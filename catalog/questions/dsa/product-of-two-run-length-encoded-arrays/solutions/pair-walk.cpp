#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> productRle(vector<vector<int>>& a, vector<vector<int>>& b) {
        vector<vector<int>> out;
        size_t i = 0, j = 0;
        int ra = a[0][1], rb = b[0][1];
        while (i < a.size() && j < b.size()) {
            int x = a[i][0], y = b[j][0];
            int take = min(ra, rb);
            int value = x * y;
            if (!out.empty() && out.back()[0] == value) {
                out.back()[1] += take;
            } else {
                out.push_back({value, take});
            }
            ra -= take;
            rb -= take;
            if (ra == 0) {
                i++;
                if (i < a.size()) ra = a[i][1];
            }
            if (rb == 0) {
                j++;
                if (j < b.size()) rb = b[j][1];
            }
        }
        return out;
    }
};
