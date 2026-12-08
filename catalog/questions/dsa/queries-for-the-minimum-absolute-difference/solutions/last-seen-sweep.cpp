#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minDifference(vector<int>& nums, vector<vector<int>>& queries) {
        int q = queries.size();
        vector<int> order(q);
        for (int i = 0; i < q; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return queries[x][1] < queries[y][1]; });
        vector<int> last(101, -1);
        vector<int> answers(q, -1);
        int at = 0;
        for (int qi : order) {
            int l = queries[qi][0], r = queries[qi][1];
            while (at <= r) {
                last[nums[at]] = at;
                at++;
            }
            int best = -1, prev = -1;
            for (int v = 1; v <= 100; v++) {
                if (last[v] >= l) {
                    if (prev != -1 && (best == -1 || v - prev < best)) best = v - prev;
                    prev = v;
                }
            }
            answers[qi] = best;
        }
        return answers;
    }
};
