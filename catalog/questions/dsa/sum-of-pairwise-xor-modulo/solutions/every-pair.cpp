#include <vector>
using namespace std;

class Solution {
public:
    int sumPairwiseXorModulo(vector<int>& arr1, vector<int>& arr2) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int x : arr1) {
            for (int y : arr2) {
                int xored = x ^ y;  // a 1 in every place where the two numbers differ
                // The full sum can pass 64 bits, so keep only the remainder.
                total = (total + xored) % MOD;
            }
        }
        return (int)total;
    }
};
