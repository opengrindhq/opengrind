#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> candyCosts(int m, vector<vector<int>>& triples) {
        vector<long long> count(m + 1, 0);
        for (auto& t : triples) {
            int left = t[0], right = t[1], x = t[2];
            for (int candy = left; candy <= right; candy++) {
                count[candy] += x;
            }
        }
        vector<int> order(m);
        iota(order.begin(), order.end(), 1);
        // Most bought first, and the lower number first when two are bought equally often.
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (count[a] != count[b]) return count[a] > count[b];
            return a < b;
        });
        vector<int> answer(m);
        for (int cost = 1; cost <= m; cost++) {
            int pick = order[cost - 1];
            long long times = count[pick];  // how often this candy is bought
            answer[pick - 1] = cost;
        }
        return answer;
    }
};
