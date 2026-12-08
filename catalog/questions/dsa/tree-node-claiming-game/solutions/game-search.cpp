#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canWin(int n, vector<vector<int>>& edges, int start) {
        vector<int> adj(n, 0);
        for (auto& e : edges) {
            adj[e[0]] |= 1 << e[1];
            adj[e[1]] |= 1 << e[0];
        }
        int full = (1 << n) - 1;
        unordered_map<int, int> memo;
        int best = -1000;
        for (int v = 0; v < n; v++) {
            if (v == start) continue;
            best = max(best, value(adj, n, full, 1 << v, 1 << start, 1, false, memo));
        }
        return best > 0;
    }

private:
    int bits(int x) {
        int count = 0;
        while (x) {
            count += x & 1;
            x >>= 1;
        }
        return count;
    }

    int value(const vector<int>& adj, int n, int full, int mine, int theirs, int turn, bool passed, unordered_map<int, int>& memo) {
        int key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        int freeNodes = full & ~(mine | theirs);
        int own = turn == 0 ? mine : theirs;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            if ((own >> i) & 1) reach |= adj[i];
        }
        int moves = reach & freeNodes;
        int result;
        if (freeNodes == 0 || (moves == 0 && passed)) {
            result = bits(mine) - bits(theirs);
        } else if (moves == 0) {
            result = value(adj, n, full, mine, theirs, 1 - turn, true, memo);
        } else {
            result = turn == 0 ? -1000 : 1000;
            for (int i = 0; i < n; i++) {
                if (((moves >> i) & 1) == 0) continue;
                int v = turn == 0
                    ? value(adj, n, full, mine | (1 << i), theirs, 1, false, memo)
                    : value(adj, n, full, mine, theirs | (1 << i), 0, false, memo);
                result = turn == 0 ? max(result, v) : min(result, v);
            }
        }
        memo[key] = result;
        return result;
    }
};
