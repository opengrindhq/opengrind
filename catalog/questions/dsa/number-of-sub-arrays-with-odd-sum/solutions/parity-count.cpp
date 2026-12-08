#include <vector>
using namespace std;

class Solution {
public:
    int numOfSubarrays(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        long long even = 1, odd = 0, answer = 0;
        int parity = 0;
        for (int x : arr) {
            parity ^= x % 2;
            if (parity) {
                answer = (answer + even) % MOD;
                odd++;
            } else {
                answer = (answer + odd) % MOD;
                even++;
            }
        }
        return (int)answer;
    }
};
