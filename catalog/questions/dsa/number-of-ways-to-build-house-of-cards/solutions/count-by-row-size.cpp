#include <vector>
using namespace std;

class Solution {
public:
    long long countHouses(int n) {
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (int t = 1; 3 * t - 1 <= n; t++) {
            int cost = 3 * t - 1;
            for (int s = n; s >= cost; s--) ways[s] += ways[s - cost];
        }
        return ways[n];
    }
};
