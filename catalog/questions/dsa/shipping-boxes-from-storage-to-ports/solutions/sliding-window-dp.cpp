#include <deque>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minTrips(vector<vector<int>>& boxes, int portsCount, int maxBoxes, int maxWeight) {
        int n = boxes.size();
        vector<long long> prefix(n + 1, 0);
        vector<int> switches(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + boxes[i][1];
        }
        for (int x = 2; x <= n; x++) {
            switches[x] = switches[x - 1] + (boxes[x - 1][0] != boxes[x - 2][0] ? 1 : 0);
        }
        vector<long long> dp(n + 1, 0);
        deque<pair<int, long long>> window;
        int lo = 0;
        for (int i = 1; i <= n; i++) {
            int j = i - 1;
            long long key = dp[j] - switches[j + 1];
            while (!window.empty() && window.back().second >= key) {
                window.pop_back();
            }
            window.push_back({j, key});
            while (prefix[i] - prefix[lo] > maxWeight || i - lo > maxBoxes) {
                lo++;
            }
            while (window.front().first < lo) {
                window.pop_front();
            }
            dp[i] = switches[i] + 2 + window.front().second;
        }
        return (int)dp[n];
    }
};
