#include <queue>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    // A row is kept in the map as text, one character for each person.
    string keyOf(const vector<int>& row) {
        return string(row.begin(), row.end());
    }

    int minSwapsCouples(vector<int>& row) {
        int n = row.size();
        unordered_map<string, int> dist;
        queue<vector<int>> waiting;
        dist[keyOf(row)] = 0;
        waiting.push(row);
        while (!waiting.empty()) {
            vector<int> state = waiting.front();
            waiting.pop();
            int swaps = dist[keyOf(state)];
            // The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
            bool settled = true;
            for (int seat = 0; seat < n; seat += 2) {
                if (state[seat + 1] != (state[seat] ^ 1)) settled = false;
            }
            if (settled) return swaps;
            // Try every swap of two seats from this row.
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    vector<int> nxt = state;
                    swap(nxt[i], nxt[j]);
                    string key = keyOf(nxt);
                    if (!dist.count(key)) {
                        dist[key] = swaps + 1;
                        waiting.push(nxt);
                    }
                }
            }
        }
        return -1;
    }
};
