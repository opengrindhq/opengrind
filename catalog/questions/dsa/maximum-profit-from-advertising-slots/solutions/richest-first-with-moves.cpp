#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(int slots, vector<int>& payments, vector<vector<int>>& requests) {
        vector<int> owner(slots, -1);
        vector<int> order(payments.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return payments[a] > payments[b]; });
        int total = 0;
        for (int company : order) {
            vector<bool> tried(slots, false);
            if (place(company, requests, owner, tried)) total += payments[company];
        }
        return total;
    }

private:
    bool place(int company, const vector<vector<int>>& requests, vector<int>& owner, vector<bool>& tried) {
        for (int slot : requests[company]) {
            if (tried[slot]) continue;
            tried[slot] = true;
            if (owner[slot] == -1 || place(owner[slot], requests, owner, tried)) {
                owner[slot] = company;
                return true;
            }
        }
        return false;
    }
};
