#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<vector<int>>& queries) {
        // starts[d - 1] is the smallest number that needs d divisions.
        long long starts[20], before[21];
        starts[0] = 1;
        for (int k = 1; k < 20; k++) starts[k] = starts[k - 1] * 4;
        // before[d] is the total for all the numbers that need fewer than d divisions.
        before[0] = before[1] = 0;
        for (int d = 1; d < 20; d++) before[d + 1] = before[d] + d * (starts[d] - starts[d - 1]);

        auto totalUpTo = [&](long long x) -> long long {
            if (x == 0) return 0;
            int d = 0;
            while (d < 20 && starts[d] <= x) d++;  // x needs d divisions
            long long below = starts[d - 1] - 1;  // the last number that needs fewer
            long long whole = before[d];
            long long count = x - below;
            long long part = count * d;
            long long total = whole + part;
            return total;
        };

        long long answer = 0;
        for (auto& q : queries) {
            long long upToHigh = totalUpTo(q[1]);
            long long beforeLow = totalUpTo(q[0] - 1);
            long long divisions = upToHigh - beforeLow;
            long long operations = (divisions + 1) / 2;
            answer += operations;
        }
        return answer;
    }
};
