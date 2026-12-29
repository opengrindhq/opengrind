#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minJumpCost(vector<int>& a, vector<int>& b, int k) {
        const long long INF = 1000000000000000000LL;
        int n = a.size();
        vector<long long> best(n, INF);  // best[i]: cheapest way to stand on i with the jumps allowed so far
        best[0] = 0;
        for (int jump = 1; jump <= k; jump++) {
            vector<long long> nxt = best;  // using fewer jumps is still allowed
            for (int j = 1; j < n; j++) {
                for (int i = 0; i < j; i++) {
                    long long gap = a[i] - a[j];
                    long long offer = best[i] + gap * gap + b[j];
                    nxt[j] = min(nxt[j], offer);
                }
            }
            best = nxt;
        }
        return best[n - 1];
    }
};
