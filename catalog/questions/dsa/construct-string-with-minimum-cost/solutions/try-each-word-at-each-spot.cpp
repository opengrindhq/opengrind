#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(string target, vector<string>& words, vector<int>& costs) {
        int n = target.size();
        const long long INF = 1LL << 60;
        vector<long long> best(n + 1, INF);  // best[i] is the cheapest cost of building the first i letters
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == INF) continue;
            for (size_t w = 0; w < words.size(); w++) {
                int end = start + (int)words[w].size();
                long long total = best[start] + costs[w];
                if (end <= n && total < best[end] && target.compare(start, words[w].size(), words[w]) == 0) {
                    best[end] = total;
                }
            }
        }
        return best[n] == INF ? -1 : (int)best[n];
    }
};
