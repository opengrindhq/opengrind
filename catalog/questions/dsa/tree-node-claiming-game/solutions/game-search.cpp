#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canWin(int n, vector<vector<int>>& edges, int start) {
        vector<int> adj(n, 0);  // bit b of adj[a] is on when a and b are joined
        for (auto& e : edges) {
            adj[e[0]] |= 1 << e[1];
            adj[e[1]] |= 1 << e[0];
        }
        int full = (1 << n) - 1;
        unordered_map<int, int> memo;
        vector<int> openings;  // the final lead after each first claim
        for (int first = 0; first < n; first++) {
            if (first != start) {
                openings.push_back(finalLead(adj, n, full, 1 << first, 1 << start, 1, false, memo));
            }
        }
        int best = *max_element(openings.begin(), openings.end());
        return best > 0;
    }

private:
    int bitCount(int x) {
        int count = 0;
        while (x) {
            count += x & 1;
            x >>= 1;
        }
        return count;
    }

    // The first player's nodes minus the second player's at the end, when both play their best from here.
    int finalLead(const vector<int>& adj, int n, int full, int mine, int theirs, int turn, bool passed, unordered_map<int, int>& memo) {
        int key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        int unclaimed = full & ~(mine | theirs);
        int own = turn == 0 ? mine : theirs;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            if ((own >> i) & 1) reach |= adj[i];
        }
        int claims = reach & unclaimed;
        int lead;
        if (unclaimed == 0 || (claims == 0 && passed)) {
            int mineCount = bitCount(mine);
            int theirsCount = bitCount(theirs);
            lead = mineCount - theirsCount;
        } else if (claims == 0) {
            lead = finalLead(adj, n, full, mine, theirs, 1 - turn, true, memo);
        } else {
            vector<int> leads;
            for (int i = 0; i < n; i++) {
                if (((claims >> i) & 1) == 0) continue;
                if (turn == 0) leads.push_back(finalLead(adj, n, full, mine | (1 << i), theirs, 1, false, memo));
                else leads.push_back(finalLead(adj, n, full, mine, theirs | (1 << i), 0, false, memo));
            }
            lead = turn == 0 ? *max_element(leads.begin(), leads.end()) : *min_element(leads.begin(), leads.end());
        }
        memo[key] = lead;
        return lead;
    }
};
