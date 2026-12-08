#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestRoom(vector<vector<int>>& rooms, vector<vector<int>>& queries) {
        int n = rooms.size();
        vector<vector<int>> byId = rooms;
        sort(byId.begin(), byId.end());
        vector<int> ids(n);
        for (int i = 0; i < n; i++) ids[i] = byId[i][0];
        vector<int> bySize(n);
        for (int i = 0; i < n; i++) bySize[i] = i;
        sort(bySize.begin(), bySize.end(), [&](int x, int y) { return byId[x][1] < byId[y][1]; });
        // right[p] leads to the first room at or after position p that is still present;
        // left[p + 1] leads to the last room at or before position p that is still present.
        vector<int> right(n + 1), left(n + 1);
        for (int i = 0; i <= n; i++) {
            right[i] = i;
            left[i] = i;
        }
        int q = queries.size();
        vector<int> qorder(q);
        for (int i = 0; i < q; i++) qorder[i] = i;
        sort(qorder.begin(), qorder.end(), [&](int x, int y) { return queries[x][1] < queries[y][1]; });
        vector<int> answers(q, -1);
        int removed = 0;
        for (int qi : qorder) {
            int preferred = queries[qi][0], need = queries[qi][1];
            while (removed < n && byId[bySize[removed]][1] < need) {
                int p = bySize[removed];
                right[p] = p + 1;
                left[p + 1] = p;
                removed++;
            }
            int pos = lower_bound(ids.begin(), ids.end(), preferred) - ids.begin();
            int r = findRoot(right, pos);
            int bestId = -1, bestDist = -1;
            if (r < n) {
                bestId = ids[r];
                bestDist = ids[r] - preferred;
            }
            int k = findRoot(left, pos);
            if (k > 0) {
                int dl = preferred - ids[k - 1];
                if (bestId == -1 || dl <= bestDist) {
                    bestId = ids[k - 1];
                    bestDist = dl;
                }
            }
            answers[qi] = bestId;
        }
        return answers;
    }

private:
    static int findRoot(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
};
