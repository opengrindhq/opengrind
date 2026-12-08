#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numFactoredBinaryTrees(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        sort(arr.begin(), arr.end());
        unordered_map<long long, long long> ways;
        long long answer = 0;
        for (int value : arr) {
            long long x = value;
            long long total = 1;  // the tree that is just x
            for (int factor : arr) {
                long long a = factor;
                if (a >= x) break;
                long long b = x / a;
                if (x % a == 0 && ways.count(b)) {
                    total = (total + ways[a] * ways[b]) % MOD;
                }
            }
            ways[x] = total;
            answer = (answer + total) % MOD;
        }
        return (int)answer;
    }
};
