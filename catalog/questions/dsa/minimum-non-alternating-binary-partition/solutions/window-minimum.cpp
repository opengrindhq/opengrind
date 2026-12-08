#include <algorithm>
#include <deque>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minPieces(string s, int frame) {
        int n = s.size();
        const int INF = 1000000000;
        vector<int> dp(n + 1, INF);
        dp[0] = 0;
        deque<int> window;
        int pushed = -1, lastPair = -1;
        for (int i = 1; i <= n; i++) {
            if (i >= 2 && s[i - 2] == s[i - 1]) lastPair = i - 2;
            while (pushed < lastPair) {
                pushed++;
                while (!window.empty() && dp[window.back()] >= dp[pushed]) window.pop_back();
                window.push_back(pushed);
            }
            int low = max(0, i - frame);
            while (!window.empty() && window.front() < low) window.pop_front();
            if (!window.empty()) dp[i] = dp[window.front()] + 1;
        }
        return dp[n] >= INF ? -1 : dp[n];
    }
};
