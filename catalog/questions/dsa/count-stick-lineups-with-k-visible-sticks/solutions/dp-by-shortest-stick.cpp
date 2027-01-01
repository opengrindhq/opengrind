#include <vector>
using namespace std;

class Solution {
public:
    int countLineups(int n, int k) {
        const long long MOD = 1000000007LL;
        // ways[seen]: lineups of the sticks so far in which `seen` sticks are seen
        vector<long long> ways(1, 1);  // no sticks: one empty lineup, nothing seen
        for (int size = 1; size <= n; size++) {
            long long places = size - 1;  // places behind another stick for the new, shortest one
            vector<long long> next(size + 1, 0);
            for (int seen = 1; seen <= size; seen++) {
                long long first = ways[seen - 1];  // the new stick stands first, so one more is seen
                long long same = seen < (int)ways.size() ? ways[seen] : 0;
                long long behind = same * places;  // it stands behind another stick, so nothing changes
                next[seen] = (first + behind) % MOD;
            }
            ways = next;
        }
        return (int)ways[k];
    }
};
