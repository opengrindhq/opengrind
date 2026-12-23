#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& arr, int diff) {
        const int MOD = 1000000007;
        int total = 0;
        for (int value : arr) total += value;
        // S1 adds up to diff more than S2, so total + diff is S1's sum twice.
        int doubled = total + diff;
        if (doubled % 2 != 0 || diff > total) return 0;
        int target = doubled / 2;
        vector<long long> ways(target + 1, 0);
        ways[0] = 1;  // the empty choice reaches sum 0
        for (int value : arr) {
            // Going down, ways[rest] has not counted this value yet, so each position is used at most once.
            for (int s = target; s >= value; s--) {
                int rest = s - value;
                long long skip = ways[s];     // value goes to S2
                long long take = ways[rest];  // value goes to S1
                ways[s] = (skip + take) % MOD;
            }
        }
        return (int)ways[target];
    }
};
