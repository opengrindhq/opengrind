#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kWeakestRows(vector<vector<int>>& mat, int k) {
        int m = (int)mat.size();
        vector<int> counts(m);
        for (int i = 0; i < m; i++) {
            const vector<int>& row = mat[i];
            int lo = 0, hi = (int)row.size();
            while (lo < hi) {
                int width = hi - lo;  // cells not settled yet
                int mid = lo + width / 2;
                int cell = row[mid];
                if (cell == 1) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            counts[i] = lo;
        }
        vector<int> order(m);
        for (int i = 0; i < m; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (counts[a] != counts[b]) return counts[a] < counts[b];
            return a < b;
        });
        order.resize(k);
        return order;
    }
};
