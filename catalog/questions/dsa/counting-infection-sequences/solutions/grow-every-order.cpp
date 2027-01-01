#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSequence(int n, vector<int>& sick) {
        const int MOD = 1000000007;
        int total = n - (int)sick.size();
        vector<vector<int>> orders(1);
        for (int turn = 1; turn <= total; turn++) {
            vector<vector<int>> longer;
            for (const vector<int>& order : orders) {
                vector<bool> caught(n, false);
                for (int person : sick) caught[person] = true;
                for (int person : order) caught[person] = true;
                for (int person = 0; person < n; person++) {
                    bool leftSick = person > 0 && caught[person - 1];
                    bool rightSick = person + 1 < n && caught[person + 1];
                    if (!caught[person] && (leftSick || rightSick)) {
                        longer.push_back(order);
                        longer.back().push_back(person);
                    }
                }
            }
            orders = move(longer);
        }
        return (int)(orders.size() % MOD);
    }
};
