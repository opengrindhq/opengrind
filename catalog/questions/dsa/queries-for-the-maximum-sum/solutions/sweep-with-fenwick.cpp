#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumSumQueries(vector<int>& nums1, vector<int>& nums2, vector<vector<int>>& queries) {
        int n = nums1.size(), q = queries.size();
        vector<int> ys(nums2);
        sort(ys.begin(), ys.end());
        ys.erase(unique(ys.begin(), ys.end()), ys.end());
        int m = ys.size();
        // Fenwick tree over places: the highest second value has place 1, so a threshold keeps places 1 to last.
        vector<int> tree(m + 1, -1);
        vector<int> byFirst(n);
        iota(byFirst.begin(), byFirst.end(), 0);
        sort(byFirst.begin(), byFirst.end(), [&](int a, int b) { return nums1[a] > nums1[b]; });
        vector<int> order(q);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return queries[a][0] > queries[b][0]; });
        vector<int> answer(q, -1);
        int p = 0;
        for (int i : order) {
            int x = queries[i][0], y = queries[i][1];
            while (p < n && nums1[byFirst[p]] >= x) {
                int j = byFirst[p];
                int value = nums1[j] + nums2[j];
                int place = m - (int)(lower_bound(ys.begin(), ys.end(), nums2[j]) - ys.begin());
                for (int pos = place; pos <= m; pos += pos & -pos) {
                    tree[pos] = max(tree[pos], value);
                }
                p++;
            }
            int best = -1;
            int last = m - (int)(lower_bound(ys.begin(), ys.end(), y) - ys.begin());
            for (int pos = last; pos > 0; pos -= pos & -pos) {
                best = max(best, tree[pos]);
            }
            answer[i] = best;
        }
        return answer;
    }
};
