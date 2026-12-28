#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        // nextFree[c] is c while no road skips city c; once one does, it points further along.
        vector<int> nextFree(n + 1);
        iota(nextFree.begin(), nextFree.end(), 0);
        auto find = [&](int at) -> int {
            while (nextFree[at] != at) {
                // Shorten the way for later visits, then take the jump.
                nextFree[at] = nextFree[nextFree[at]];
                at = nextFree[at];
            }
            return at;
        };
        int skipped = 0;
        vector<int> answer;
        answer.reserve(queries.size());
        for (auto& q : queries) {
            int u = q[0], v = q[1];
            int first = u + 1;
            int found = find(first);
            while (found < v) {
                int city = found;
                nextFree[city] = city + 1;
                skipped++;
                found = find(city + 1);
            }
            answer.push_back(n - 1 - skipped);
        }
        return answer;
    }
};
