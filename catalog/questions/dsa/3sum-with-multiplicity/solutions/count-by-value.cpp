#include <vector>
using namespace std;

class Solution {
public:
    int threeSumMulti(vector<int>& arr, int target) {
        vector<long long> copies(101, 0);
        for (int x : arr) copies[x]++;
        long long total = 0;
        for (int a = 0; a <= 100; a++) {
            for (int b = a; b <= 100; b++) {
                int c = target - a - b;
                if (c < b || c > 100) continue;
                long long ways;
                if (a == b && b == c) ways = copies[a] * (copies[a] - 1) * (copies[a] - 2) / 6;
                else if (a == b) ways = copies[a] * (copies[a] - 1) / 2 * copies[c];
                else if (b == c) ways = copies[a] * (copies[b] * (copies[b] - 1) / 2);
                else ways = copies[a] * copies[b] * copies[c];
                total += ways;
            }
        }
        return (int)(total % 1000000007LL);
    }
};
