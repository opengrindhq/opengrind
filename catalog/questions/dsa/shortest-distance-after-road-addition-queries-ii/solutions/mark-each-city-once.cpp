#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        vector<int> nextFree(n + 1);
        iota(nextFree.begin(), nextFree.end(), 0);
        auto find = [&](int x) -> int {
            while (nextFree[x] != x) {
                nextFree[x] = nextFree[nextFree[x]];
                x = nextFree[x];
            }
            return x;
        };
        vector<int> answer;
        answer.reserve(queries.size());
        int skipped = 0;
        for (auto& q : queries) {
            int x = find(q[0] + 1);
            while (x < q[1]) {
                skipped++;
                nextFree[x] = x + 1;
                x = find(x + 1);
            }
            answer.push_back(n - 1 - skipped);
        }
        return answer;
    }
};
