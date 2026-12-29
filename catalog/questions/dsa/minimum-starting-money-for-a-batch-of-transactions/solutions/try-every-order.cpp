#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long startingMoney(vector<vector<int>>& transactions) {
        vector<vector<int>> order = transactions;
        sort(order.begin(), order.end());
        long long most = 0;
        do {
            vector<long long> before;  // how far down the money is before each transaction; negative means up
            vector<long long> starts;  // the starting money each transaction asks for
            long long down = 0;
            for (const vector<int>& t : order) {
                int cost = t[0], cashback = t[1];
                before.push_back(down);
                starts.push_back(down + cost);
                down += cost - cashback;
            }
            long long need = *max_element(starts.begin(), starts.end());
            most = max(most, need);
        } while (next_permutation(order.begin(), order.end()));
        return most;
    }
};
