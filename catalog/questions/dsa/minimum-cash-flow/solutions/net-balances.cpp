#include <vector>
using namespace std;

class Solution {
public:
    int minCashFlow(vector<vector<int>>& money) {
        int n = money.size();
        vector<long long> balance(n, 0);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                // Person i owes person j: out of one balance, into the other.
                balance[i] -= money[i][j];
                balance[j] += money[i][j];
            }
        }
        long long total = 0;
        for (int person = 0; person < n; person++) {
            if (balance[person] > 0) total += balance[person];
        }
        return (int)total;
    }
};
