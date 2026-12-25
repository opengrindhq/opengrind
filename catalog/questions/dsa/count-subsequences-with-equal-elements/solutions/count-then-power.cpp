#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubsequences(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        unordered_map<int, int> counts;
        for (int x : arr) counts[x]++;
        long long total = 0;
        for (auto& kv : counts) {
            long long power = 1;
            for (int i = 0; i < kv.second; i++) power = power * 2 % MOD;
            long long added = power - 1;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
