#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countGoodArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        long long fills = m;
        for (int i = 0; i < n - 1 - k; i++) fills = fills * (m - 1) % MOD;
        // row[copies]: the ways to choose that many copying positions out of the spots so far.
        vector<long long> row = {1};
        for (int spots = 1; spots < n; spots++) {
            vector<long long> grown;
            for (int copies = 0; copies <= min(spots, k); copies++) {
                long long ifChanges = copies < spots ? row[copies] : 0;
                long long ifCopies = copies > 0 ? row[copies - 1] : 0;
                long long shapes = (ifChanges + ifCopies) % MOD;
                grown.push_back(shapes);
            }
            row = grown;
        }
        return (int)(row[k] * fills % MOD);
    }
};
