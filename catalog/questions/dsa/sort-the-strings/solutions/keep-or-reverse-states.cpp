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
        long long best[2] = {0, costs[0]};  // cheapest totals: this word kept, this word reversed
        for (int i = 1; i < n; i++) {
            const string* before[2] = {&words[i - 1], &flipped[i - 1]};
            const string* forms[2] = {&words[i], &flipped[i]};
            long long adds[2] = {0, costs[i]};
            long long current[2] = {INF, INF};
            for (int s = 0; s < 2; s++) {
                bool keptFits = *before[0] <= *forms[s];
                bool reversedFits = *before[1] <= *forms[s];
                long long start = min(keptFits ? best[0] : INF, reversedFits ? best[1] : INF);
                long long total = start == INF ? INF : start + adds[s];
                current[s] = total;
            }
            best[0] = current[0];
            best[1] = current[1];
        }
        long long result = min(best[0], best[1]);
        return result == INF ? -1 : (int)result;
    }
};
