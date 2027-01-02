#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxCoins(vector<int>& heroes, vector<int>& monsters, vector<int>& coins) {
        int m = monsters.size();
        // Sort positions, so each monster keeps its own coins.
        vector<int> order(m);
        for (int i = 0; i < m; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return monsters[a] < monsters[b]; });
        vector<int> powers(m), rewards(m);
        vector<int> totals(m + 1, 0);  // totals[k] is the coins of the k weakest monsters
        for (int k = 0; k < m; k++) {
            powers[k] = monsters[order[k]];
            rewards[k] = coins[order[k]];
            totals[k + 1] = totals[k] + rewards[k];
        }

        vector<int> answer;
        for (int hero : heroes) {
            // The hero beats the first lo monsters, and none from index hi on.
            int lo = 0, hi = m;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (powers[mid] <= hero) lo = mid + 1;
                else hi = mid;
            }
            answer.push_back(totals[lo]);
        }
        return answer;
    }
};
