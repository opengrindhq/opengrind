#include <vector>
#include <string>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    int sumDistance(vector<int>& nums, string s, int d) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        vector<double> at(n);  // where each robot is, from left to right
        vector<int> way(n);
        for (int i = 0; i < n; i++) {
            at[i] = nums[order[i]];
            way[i] = s[order[i]] == 'R' ? 1 : -1;
        }
        double t = 0;
        while (t < d) {
            // Only neighbours that face each other can meet, and they close in at 2 units a second.
            double wait = d - t;
            for (int i = 0; i + 1 < n; i++) {
                if (way[i] > way[i + 1]) wait = min(wait, (at[i + 1] - at[i]) / 2);
            }
            for (int i = 0; i < n; i++) at[i] += way[i] * wait;
            for (int i = 0; i + 1 < n; i++) {
                if (at[i] == at[i + 1]) {
                    way[i] = -1;  // they met, so both turn around
                    way[i + 1] = 1;
                }
            }
            t += wait;
        }

        long long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            for (int j = i + 1; j < n; j++) {
                total = (total + (long long)at[j] - (long long)at[i]) % MOD;
            }
        }
        return (int)total;
    }
};
