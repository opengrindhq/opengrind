#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubsequences(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (size_t i = 0; i < arr.size(); i++) {
            int x = arr[i];
            bool seen = false;
            for (size_t j = 0; j < i; j++) {
                if (arr[j] == x) {
                    seen = true;
                    break;
                }
            }
            if (seen) continue;
            int c = 0;
            for (int y : arr) {
                if (y == x) c++;
            }
            long long power = 1;
            for (int k = 0; k < c; k++) power = power * 2 % MOD;
            long long added = power - 1;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
