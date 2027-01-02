#include <algorithm>
#include <queue>
#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        if (multiplier == 1) {
            vector<int> same;
            for (int v : nums) same.push_back(v % MOD);
            return same;
        }
        vector<long long> vals(nums.begin(), nums.end());
        long long biggest = *max_element(vals.begin(), vals.end());
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int i = 0; i < n; i++) heap.push({vals[i], i});

        // Multiply the smallest while the result stays at most the largest. Values never pass the largest this way.
        long long done = 0;
        while (done < k) {
            auto [v, i] = heap.top();
            long long grown = v * multiplier;
            if (grown > biggest) break;
            heap.pop();
            vals[i] = grown;
            heap.push({vals[i], i});
            done++;
        }

        // Now the smallest times the multiplier beats every number, so the rest run in rounds. Each round
        // multiplies every number once, in the order of (value, index) seen here.
        long long rest = k - done;
        long long rounds = rest / n;
        int extra = rest % n;
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            return vals[a] != vals[b] ? vals[a] < vals[b] : a < b;
        });
        vector<long long> times(n, rounds);
        for (int t = 0; t < extra; t++) times[order[t]]++;

        vector<int> result(n);
        for (int i = 0; i < n; i++) {
            long long value = vals[i] % MOD * powMod(multiplier, times[i], MOD) % MOD;
            result[i] = (int)value;
        }
        return result;
    }

private:
    static long long powMod(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
