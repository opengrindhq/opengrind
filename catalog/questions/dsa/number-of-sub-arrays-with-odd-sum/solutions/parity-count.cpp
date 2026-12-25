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
            long long found;
            if (parity) {
                found = even;
                odd++;
            } else {
                found = odd;
                even++;
            }
            answer = (answer + found) % MOD;
        }
        return (int)answer;
    }
};
