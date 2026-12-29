#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long startingMoney(vector<vector<int>>& transactions) {
        int n = transactions.size();
        vector<int> losses;
        for (const vector<int>& t : transactions) losses.push_back(max(0, t[0] - t[1]));
        long long most = 0;
        for (int i = 0; i < n; i++) {
            long long lostBefore = 0;  // every other loss, all of them before transaction i
            for (int j = 0; j < n; j++) {
                if (j != i) lostBefore += losses[j];
            }
            int cost = transactions[i][0];
            long long need = lostBefore + cost;
            most = max(most, need);
        }
        return most;
    }
};
