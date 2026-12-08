#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countEvenOddSums(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        bool hasOdd = false;
        for (int x : arr) {
            if (x % 2 != 0) {
                hasOdd = true;
                break;
            }
        }
        int e = hasOdd ? (int)arr.size() - 1 : (int)arr.size();
        long long p = 1;
        for (int i = 0; i < e; i++) p = p * 2 % MOD;
        int even = (int)((p - 1 + MOD) % MOD);
        if (!hasOdd) return {even, 0};
        return {even, (int)p};
    }
};
