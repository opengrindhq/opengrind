#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> candyCosts(int m, vector<vector<int>>& triples) {
        vector<long long> diff(m + 2, 0);
        for (auto& t : triples) {
            diff[t[0]] += t[2];
            diff[t[1] + 1] -= t[2];
        }
        vector<long long> count(m);
        long long running = 0;
        for (int i = 1; i <= m; i++) {
            running += diff[i];
            count[i - 1] = running;
        }
        vector<int> order(m);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (count[a] != count[b]) return count[a] > count[b];
            return a < b;
        });
        vector<int> answer(m);
        for (int r = 0; r < m; r++) answer[order[r]] = r + 1;
        return answer;
    }
};
