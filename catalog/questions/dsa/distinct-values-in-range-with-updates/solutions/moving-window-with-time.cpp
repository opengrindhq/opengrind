#include <algorithm>
#include <cmath>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctInRanges(vector<int>& nums, vector<vector<int>>& ops) {
        vector<int> updPos(ops.size()), updVal(ops.size());
        int u = 0;
        struct Query { int l, r, t, idx; };
        vector<Query> qs;
        for (auto& op : ops) {
            if (op[0] == 1) {
                qs.push_back({op[1] - 1, op[2] - 1, u, (int)qs.size()});
            } else {
                updPos[u] = op[1] - 1;
                updVal[u] = op[2];
                u++;
            }
        }
        vector<int> arr = nums;
        int block = max(1, (int)round(pow((double)nums.size(), 2.0 / 3.0)));
        sort(qs.begin(), qs.end(), [block](const Query& a, const Query& b) {
            if (a.l / block != b.l / block) return a.l / block < b.l / block;
            if (a.r / block != b.r / block) return a.r / block < b.r / block;
            return a.t < b.t;
        });
        vector<int> freq(1000001, 0);
        int distinct = 0;
        int cl = 0, cr = -1, ct = 0;
        vector<int> answers(qs.size(), 0);
        for (const Query& q : qs) {
            while (ct != q.t) {
                bool forward = ct < q.t;
                int k = forward ? ct : ct - 1;
                int p = updPos[k];
                int v = updVal[k];
                if (cl <= p && p <= cr) {
                    if (--freq[arr[p]] == 0) distinct--;
                    if (freq[v]++ == 0) distinct++;
                }
                swap(arr[p], updVal[k]);
                ct = forward ? k + 1 : k;
            }
            while (cr < q.r) {
                cr++;
                if (freq[arr[cr]]++ == 0) distinct++;
            }
            while (cl > q.l) {
                cl--;
                if (freq[arr[cl]]++ == 0) distinct++;
            }
            while (cr > q.r) {
                if (--freq[arr[cr]] == 0) distinct--;
                cr--;
            }
            while (cl < q.l) {
                if (--freq[arr[cl]] == 0) distinct--;
                cl++;
            }
            answers[q.idx] = distinct;
        }
        return answers;
    }
};
