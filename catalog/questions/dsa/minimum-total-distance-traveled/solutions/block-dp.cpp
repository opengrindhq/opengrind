#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTotalDistance(vector<int>& robot, vector<vector<int>>& factory) {
        vector<int> robots = robot;
        vector<vector<int>> sites = factory;
        sort(robots.begin(), robots.end());
        sort(sites.begin(), sites.end());
        int n = robots.size();
        const long long inf = 1000000000000000000LL; // room to add a real distance without overflow
        // best[i]: the least total distance to repair the first i robots with the factories seen so far.
        vector<long long> best(n + 1, inf);
        best[0] = 0;
        for (const vector<int>& site : sites) {
            long long pos = site[0];
            int limit = site[1];
            vector<long long> nxt = best; // this factory may take nobody
            for (int i = 1; i <= n; i++) {
                long long walks = 0;
                for (int k = 1; k <= min(limit, i); k++) {
                    int first = i - k;
                    long long walk = robots[first] < pos ? pos - robots[first] : robots[first] - pos;
                    walks += walk; // the last k of the first i robots, all walking here
                    long long before = best[first];
                    long long total = before + walks;
                    if (before < inf && total < nxt[i]) nxt[i] = total;
                }
            }
            best = nxt;
        }
        return best[n];
    }
};
