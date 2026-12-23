#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& arr, int diff) {
        const long long MOD = 1000000007LL;
        int n = arr.size();
        long long count = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            // Bit i of mask says whether position i is in S1.
            vector<int> first, second;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) first.push_back(arr[i]);
                else second.push_back(arr[i]);
            }
            int firstSum = 0, secondSum = 0;
            for (int value : first) firstSum += value;
            for (int value : second) secondSum += value;
            int gap = firstSum - secondSum;
            if (gap == diff) count++;
        }
        return (int)(count % MOD);
    }
};
