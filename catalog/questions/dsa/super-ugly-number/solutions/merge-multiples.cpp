#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int nthSuperUglyNumber(int n, vector<int>& primes) {
        vector<long long> ugly = {1};
        vector<int> pointer(primes.size(), 0);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int j = 0; j < (int)primes.size(); j++) heap.push({primes[j], j});
        while ((int)ugly.size() < n) {
            long long value = heap.top().first;
            ugly.push_back(value);
            // Several primes can reach the same value; each of them moves on, so the value is listed once.
            while (!heap.empty() && heap.top().first == value) {
                int j = heap.top().second;
                heap.pop();
                pointer[j]++;
                long long product = ugly[pointer[j]] * primes[j];
                heap.push({product, j});
            }
        }
        return (int)ugly[n - 1];
    }
};
