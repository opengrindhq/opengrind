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
                int mid = (lo + hi) / 2;
                if (row[mid] == 1) {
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
