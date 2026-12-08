#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayMedians(vector<int>& arr, vector<int>& starts, vector<int>& ends) {
        vector<int> values(arr);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int top = (int)values.size() - 1;
        vector<int> lc(1, 0), rc(1, 0), cnt(1, 0);
        function<int(int, int, int, int)> insert = [&](int prev, int lo, int hi, int pos) {
            int node = (int)cnt.size();
            int l = lc[prev], r = rc[prev], c = cnt[prev] + 1;
            lc.push_back(l);
            rc.push_back(r);
            cnt.push_back(c);
            if (lo < hi) {
                int mid = (lo + hi) / 2;
                if (pos <= mid) {
                    int child = insert(l, lo, mid, pos);
                    lc[node] = child;
                } else {
                    int child = insert(r, mid + 1, hi, pos);
                    rc[node] = child;
                }
            }
            return node;
        };
        vector<int> roots(1, 0);
        for (int v : arr) {
            int rank = (int)(lower_bound(values.begin(), values.end(), v) - values.begin());
            roots.push_back(insert(roots.back(), 0, top, rank));
        }
        vector<int> answers(starts.size());
        for (size_t q = 0; q < starts.size(); q++) {
            int a = roots[starts[q] - 1], b = roots[ends[q]];
            int len = ends[q] - starts[q] + 1;
            int k = (len + 1) / 2;
            int lo = 0, hi = top;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int inLeft = cnt[lc[b]] - cnt[lc[a]];
                if (k <= inLeft) {
                    a = lc[a];
                    b = lc[b];
                    hi = mid;
                } else {
                    k -= inLeft;
                    a = rc[a];
                    b = rc[b];
                    lo = mid + 1;
                }
            }
            answers[q] = values[lo];
        }
        return answers;
    }
};
