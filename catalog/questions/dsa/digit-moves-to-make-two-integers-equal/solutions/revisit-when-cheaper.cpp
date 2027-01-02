#include <climits>
#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(int n, int m) {
        int digits = to_string(n).size();
        int size = 1;
        for (int i = 0; i < digits; i++) size *= 10;
        vector<bool> prime(size, true);
        prime[0] = prime[1] = false;
        for (int p = 2; p * p < size; p++) {
            if (prime[p]) {
                for (int q = p * p; q < size; q += p) prime[q] = false;
            }
        }
        if (prime[n] || prime[m]) return -1;
        vector<int> best(size, INT_MAX);  // the least total found so far for each value
        best[n] = n;
        queue<int> waiting;  // values whose neighbours still need a look, in the order they were added
        waiting.push(n);
        while (!waiting.empty()) {
            int value = waiting.front();
            waiting.pop();
            int unit = 1;
            for (int place = 0; place < digits; place++) {
                int digit = value / unit % 10;
                for (int step = 1; step >= -1; step -= 2) {
                    if (digit + step < 0 || digit + step > 9) continue;
                    int next = value + step * unit;
                    if (prime[next]) continue;
                    int total = best[value] + next;
                    // A total no lower than the target's can't lead to a cheaper route.
                    if (total < best[next] && total < best[m]) {
                        best[next] = total;
                        if (next != m) waiting.push(next);
                    }
                }
                unit *= 10;
            }
        }
        return best[m] == INT_MAX ? -1 : best[m];
    }
};
