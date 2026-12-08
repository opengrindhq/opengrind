#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<vector<int>>& queries) {
        long long starts[20], before[21];
        starts[0] = 1;
        for (int k = 1; k < 20; k++) starts[k] = starts[k - 1] * 4;
        before[1] = 0;
        for (int d = 1; d < 20; d++) before[d + 1] = before[d] + d * (starts[d] - starts[d - 1]);

        auto digitTotal = [&](long long x) -> long long {
            if (x == 0) return 0;
            int d = 0;
            while (d < 20 && starts[d] <= x) d++;
            return before[d] + d * (x - starts[d - 1] + 1);
        };

        long long answer = 0;
        for (auto& q : queries) {
            long long digits = digitTotal(q[1]) - digitTotal(q[0] - 1);
            answer += (digits + 1) / 2;
        }
        return answer;
    }
};
