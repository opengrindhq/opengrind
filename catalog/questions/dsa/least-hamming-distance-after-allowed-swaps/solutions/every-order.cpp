#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int leastHammingDistance(vector<int>& source, vector<int>& target, vector<vector<int>>& allowedSwaps) {
        int n = source.size();
        vector<vector<int>> orders = {source};  // every order found, in the order we try them
        set<vector<int>> seen = {source};
        int best = n;
        for (size_t at = 0; at < orders.size(); at++) {  // the list grows while we walk it
            vector<int> cur = orders[at];
            int distance = 0;
            for (int i = 0; i < n; i++) {
                if (cur[i] != target[i]) distance++;
            }
            best = min(best, distance);
            for (auto& pair : allowedSwaps) {
                vector<int> order = cur;
                swap(order[pair[0]], order[pair[1]]);
                if (seen.insert(order).second) orders.push_back(order);
            }
        }
        return best;
    }
};
