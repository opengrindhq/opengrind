#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minTransactions(vector<vector<int>>& transactions) {
        vector<int> balance(12, 0);
        for (auto& t : transactions) {
            balance[t[0]] -= t[2];
            balance[t[1]] += t[2];
        }
        vector<int> debts;
        for (int b : balance)
            if (b != 0) debts.push_back(b);
        int k = debts.size();
        int size = 1 << k;
        vector<int> total(size, 0), best(size, 0);
        for (int mask = 1; mask < size; mask++) {
            int low = mask & -mask;
            total[mask] = total[mask ^ low] + debts[__builtin_ctz(low)];
        }
        for (int mask = 1; mask < size; mask++) {
            for (int i = 0; i < k; i++)
                if (mask >> i & 1) best[mask] = max(best[mask], best[mask ^ (1 << i)]);
            if (total[mask] == 0) best[mask]++;
        }
        return k - best[size - 1];
    }
};
