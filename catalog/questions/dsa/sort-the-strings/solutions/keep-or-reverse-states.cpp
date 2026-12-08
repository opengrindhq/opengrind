#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minReverseCost(vector<string>& words, vector<int>& costs) {
        const long long INF = 1LL << 62;
        int n = words.size();
        vector<string> flipped(n);
        for (int i = 0; i < n; i++) flipped[i] = string(words[i].rbegin(), words[i].rend());
        long long best[2] = {0, costs[0]};
        for (int i = 1; i < n; i++) {
            const string* forms[2] = {&words[i], &flipped[i]};
            long long add[2] = {0, costs[i]};
            long long current[2] = {INF, INF};
            for (int s = 0; s < 2; s++)
                for (int t = 0; t < 2; t++) {
                    if (best[t] == INF) continue;
                    const string& prev = t == 0 ? words[i - 1] : flipped[i - 1];
                    if (prev <= *forms[s]) current[s] = min(current[s], best[t] + add[s]);
                }
            best[0] = current[0];
            best[1] = current[1];
        }
        long long result = min(best[0], best[1]);
        return result == INF ? -1 : (int)result;
    }
};
