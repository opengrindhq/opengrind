#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minDifference(vector<int>& nums, vector<vector<int>>& queries) {
        int q = queries.size();
        vector<int> order(q); // smallest right end first
        for (int i = 0; i < q; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int x, int y) { return queries[x][1] < queries[y][1]; });
        vector<int> last(101, -1); // last[v]: the last index where v was read, -1 before the first
        vector<int> answers(q, -1);
        int at = 0;
        for (int qi : order) {
            int l = queries[qi][0], r = queries[qi][1];
            while (at <= r) {
                int value = nums[at];
                last[value] = at;
                at++;
            }
            vector<int> values; // each value inside the window, in order
            for (int v = 1; v <= 100; v++) {
                if (last[v] >= l) values.push_back(v);
            }
            int best = -1;
            for (int i = 0; i + 1 < (int)values.size(); i++) {
                if (best == -1 || values[i + 1] - values[i] < best) {
                    int low = values[i], high = values[i + 1]; // the closest pair so far
                    best = high - low;
                }
            }
            answers[qi] = best;
        }
        return answers;
    }
};
