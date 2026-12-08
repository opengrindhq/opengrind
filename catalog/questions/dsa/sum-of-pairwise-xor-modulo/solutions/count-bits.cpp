#include <vector>
using namespace std;

class Solution {
public:
    int sumPairwiseXorModulo(vector<int>& arr1, vector<int>& arr2) {
        const long long MOD = 1000000007LL;
        long long n = arr1.size();
        long long total = 0;
        for (int b = 0; b < 31; b++) {
            long long ones1 = 0, ones2 = 0;
            for (int x : arr1) ones1 += (x >> b) & 1;
            for (int y : arr2) ones2 += (y >> b) & 1;
            long long differing = ones1 * (n - ones2) + (n - ones1) * ones2;
            total = (total + differing % MOD * ((1LL << b) % MOD)) % MOD;
        }
        return (int)total;
    }
};
