#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCount(vector<int>& banned, int n, int maxSum) {
        long long total = 0;
        int count = 0;
        for (int x = 1; x <= n; x++) {
            if (find(banned.begin(), banned.end(), x) != banned.end()) continue;
            if (total + x > maxSum) break;
            total += x;
            count++;
        }
        return count;
    }
};
