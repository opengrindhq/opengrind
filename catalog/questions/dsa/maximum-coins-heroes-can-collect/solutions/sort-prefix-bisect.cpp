#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxCoins(vector<int>& heroes, vector<int>& monsters, vector<int>& coins) {
        int m = monsters.size();
        vector<int> order(m);
        for (int i = 0; i < m; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return monsters[a] < monsters[b]; });
        vector<int> powers(m), totals(m + 1, 0);
        for (int k = 0; k < m; k++) {
            powers[k] = monsters[order[k]];
            totals[k + 1] = totals[k] + coins[order[k]];
        }
        vector<int> answer;
        for (int h : heroes) {
            int cnt = upper_bound(powers.begin(), powers.end(), h) - powers.begin();
            answer.push_back(totals[cnt]);
        }
        return answer;
    }
};
