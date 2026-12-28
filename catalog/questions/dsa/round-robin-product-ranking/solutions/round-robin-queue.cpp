#include <algorithm>
#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> roundRobinRanking(vector<vector<int>>& companies) {
        int n = companies.size();
        vector<vector<int>> lists(companies);
        vector<int> taken(n, 0);
        queue<int> turns;
        for (int i = 0; i < n; i++) {
            sort(lists[i].begin(), lists[i].end(), greater<int>());
            if (!lists[i].empty()) turns.push(i);
        }
        vector<int> out;
        while (!turns.empty()) {
            int i = turns.front();
            turns.pop();
            int place = taken[i];
            int product = lists[i][place];
            out.push_back(product);
            taken[i]++;
            if (taken[i] < (int)lists[i].size()) turns.push(i);
        }
        return out;
    }
};
