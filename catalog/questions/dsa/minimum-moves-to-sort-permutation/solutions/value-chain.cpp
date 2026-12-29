#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& arr) {
        int n = arr.size();
        vector<int> pos(n + 1);
        for (int i = 0; i < n; i++) pos[arr[i]] = i;
        int best = 1, run = 1;
        for (int v = 2; v <= n; v++) {
            int before = pos[v - 1];
            int here = pos[v];
            run = before < here ? run + 1 : 1;
            best = max(best, run);
        }
        int moves = n - best;
        return moves;
    }
};
