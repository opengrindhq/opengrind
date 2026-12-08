#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countGp(vector<int>& nums, int ratio) {
        const long long MOD = 1000000007LL;
        unordered_map<long long, long long> left, right;
        for (int x : nums) right[x]++;
        long long total = 0;
        for (int x : nums) {
            right[x]--;
            if (x % ratio == 0) {
                total = (total + left[x / ratio] * right[(long long)x * ratio]) % MOD;
            }
            left[x]++;
        }
        return (int)total;
    }
};
