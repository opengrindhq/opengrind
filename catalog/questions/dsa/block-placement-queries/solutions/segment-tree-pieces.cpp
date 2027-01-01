#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> getResults(vector<vector<int>>& queries) {
        int top = 2;
        for (auto& q : queries) top = max(top, q[1] + 2);
        int size = 1;
        while (size < top) size *= 2;
        vector<int> first(2 * size, -1), last(2 * size, -1), widest(2 * size, 0);

        auto putObstacle = [&](int pos) {
            int i = pos + size;
            first[i] = last[i] = pos;
            for (i /= 2; i > 0; i /= 2) {
                int left = 2 * i, right = 2 * i + 1;
                if (first[left] < 0) {
                    first[i] = first[right]; last[i] = last[right]; widest[i] = widest[right];
                } else if (first[right] < 0) {
                    first[i] = first[left]; last[i] = last[left]; widest[i] = widest[left];
                } else {
                    first[i] = first[left];
                    last[i] = last[right];
                    widest[i] = max({widest[left], widest[right], first[right] - last[left]});
                }
            }
        };

        // The start of the line behaves like an obstacle at 0.
        int spot = 0;
        putObstacle(spot);
        vector<bool> results;
        for (auto& q : queries) {
            if (q[0] == 1) {
                spot = q[1];
                putObstacle(spot);
                continue;
            }
            int x = q[1], block = q[2];
            vector<int> leftNodes, rightNodes;
            int lo = size, hi = x + 1 + size;
            while (lo < hi) {
                if (lo & 1) leftNodes.push_back(lo++);
                if (hi & 1) rightNodes.push_back(--hi);
                lo >>= 1;
                hi >>= 1;
            }
            vector<int> nodes = leftNodes;
            nodes.insert(nodes.end(), rightNodes.rbegin(), rightNodes.rend());
            // best is the widest piece so far, and end is the last obstacle so far.
            int best = 0, end = -1;
            for (int node : nodes) {
                if (first[node] < 0) continue;
                best = max(best, widest[node]);
                if (end >= 0) {
                    int gap = first[node] - end;
                    best = max(best, gap);
                }
                end = last[node];
            }
            // The last piece runs from the last obstacle up to x.
            int tail = x - end;
            results.push_back(max(best, tail) >= block);
        }
        return results;
    }
};
