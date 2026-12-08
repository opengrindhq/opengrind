#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& arr, int diff) {
        const long long MOD = 1000000007LL;
        int total = 0;
        for (int value : arr) total += value;
        if ((total + diff) % 2 != 0 || diff > total) return 0;
        int target = (total + diff) / 2;
        vector<long long> ways(target + 1, 0);
        ways[0] = 1;
        for (int value : arr) {
            for (int s = target; s >= value; s--)
                ways[s] = (ways[s] + ways[s - value]) % MOD;
        }
        return (int)ways[target];
    }
};
