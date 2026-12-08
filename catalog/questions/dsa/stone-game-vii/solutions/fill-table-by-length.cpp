#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int stoneGameVii(vector<int>& stones) {
        int n = stones.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stones[i];
        vector<long long> gap(n, 0);
        for (int length = 2; length <= n; length++) {
            vector<long long> filled(n - length + 1, 0);
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                long long takeLeft = (prefix[j + 1] - prefix[i + 1]) - gap[i + 1];
                long long takeRight = (prefix[j] - prefix[i]) - gap[i];
                filled[i] = max(takeLeft, takeRight);
            }
            gap = filled;
        }
        return (int)gap[0];
    }
};
