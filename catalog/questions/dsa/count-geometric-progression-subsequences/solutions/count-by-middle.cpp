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
            long long made = 0;
            int rest = x % ratio;
            if (rest == 0) {
                long long first = x / ratio;
                long long last = (long long)x * ratio;
                long long before = left.count(first) ? left[first] : 0;
                long long after = right.count(last) ? right[last] : 0;
                made = before * after;
            }
            total = (total + made) % MOD;
            left[x]++;
        }
        return (int)total;
    }
};
