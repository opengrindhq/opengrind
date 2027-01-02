#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minReverseOperations(int n, int p, vector<int>& banned, int k) {
        vector<bool> blocked(n, false);
        for (int c : banned) blocked[c] = true;
        vector<int> dist(n, -1);
        dist[p] = 0;
        vector<int> queue = {p};
        for (size_t head = 0; head < queue.size(); head++) {
            int q = queue[head];
            int moves = dist[q] + 1;
            // Blocks of k cells that hold q start at every s in this range.
            for (int s = max(0, q - k + 1); s <= min(q, n - k); s++) {
                int end = s + k - 1;
                int t = s + end - q;  // where the 1 lands: as far from the block's end as q is from its start
                if (!blocked[t] && dist[t] == -1) {
                    dist[t] = moves;
                    queue.push_back(t);
                }
            }
        }
        return dist;
    }
};
