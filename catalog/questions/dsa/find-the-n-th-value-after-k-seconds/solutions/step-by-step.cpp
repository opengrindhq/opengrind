#include <vector>
using namespace std;

class Solution {
public:
    int valueAfterKSeconds(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> cells(n, 1);
        for (int second = 1; second <= k; second++) {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                long long left = total; // the cells before this one, already added up
                long long own = cells[i]; // this cell's value before this second
                total = (left + own) % MOD;
                cells[i] = total;
            }
        }
        return (int)cells[n - 1];
    }
};
