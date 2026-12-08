#include <vector>
using namespace std;

class Solution {
public:
    int minCashFlow(vector<vector<int>>& money) {
        int n = money.size();
        vector<long long> balance(n, 0);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                balance[i] -= money[i][j];
                balance[j] += money[i][j];
            }
        }
        long long total = 0;
        for (long long b : balance) {
            if (b > 0) total += b;
        }
        return (int)total;
    }
};
