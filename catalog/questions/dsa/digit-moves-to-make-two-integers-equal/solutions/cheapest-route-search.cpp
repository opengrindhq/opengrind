#include <climits>
#include <queue>
#include <string>
#include <utility>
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
        vector<int> best(size, INT_MAX);
        best[n] = n;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        heap.push({n, n});
        while (!heap.empty()) {
            int cost = heap.top().first;
            int value = heap.top().second;
            heap.pop();
            if (value == m) return cost;
            if (cost > best[value]) continue;
            int unit = 1;
            for (int place = 0; place < digits; place++) {
                int digit = value / unit % 10;
                for (int step = -1; step <= 1; step += 2) {
                    if (digit + step < 0 || digit + step > 9) continue;
                    int next = value + step * unit;
                    if (prime[next]) continue;
                    if (cost + next < best[next]) {
                        best[next] = cost + next;
                        heap.push({cost + next, next});
                    }
                }
                unit *= 10;
            }
        }
        return -1;
    }
};
