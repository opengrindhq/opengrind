#include <vector>
using namespace std;

class Solution {
public:
    int threeSumMulti(vector<int>& arr, int target) {
        vector<long long> count(101, 0);
        for (int x : arr) count[x]++;
        long long total = 0;
        for (int a = 0; a <= 100; a++) {
            for (int b = a; b <= 100; b++) {
                int c = target - a - b;
                if (c < b || c > 100) continue;
                long long ways;
                if (a == b && b == c) ways = count[a] * (count[a] - 1) * (count[a] - 2) / 6;
                else if (a == b) ways = count[a] * (count[a] - 1) / 2 * count[c];
                else if (b == c) ways = count[a] * (count[b] * (count[b] - 1) / 2);
                else ways = count[a] * count[b] * count[c];
                total += ways;
            }
        }
        return (int)(total % 1000000007LL);
    }
};
