#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubMultisets(vector<int>& nums, int l, int r) {
        const long long MOD = 1000000007LL;
        map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        long long zeros = counts.count(0) ? counts[0] : 0;
        counts.erase(0);
        int total = 0;
        for (int x : nums) {
            total += x;
        }
        // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
        vector<long long> ways(total + 1, 0);
        ways[0] = 1;
        for (auto& [value, count] : counts) {
            // Running sums along each chain of sums that differ by value: summed[s] adds ways[s], ways[s - value], and so on.
            vector<long long> summed(total + 1, 0);
            for (int s = 0; s <= total; s++) {
                summed[s] = (ways[s] + (s >= value ? summed[s - value] : 0)) % MOD;
            }
            // Taking 0 to count copies covers a window of count + 1 steps, so it is a difference of two running sums.
            long long step = (long long)(count + 1) * value;
            vector<long long> next(total + 1, 0);
            for (int s = 0; s <= total; s++) {
                long long back = (s >= step) ? summed[s - step] : 0;
                next[s] = ((summed[s] - back) % MOD + MOD) % MOD;
            }
            ways = next;
        }
        long long answer = 0;
        for (int s = l; s <= r && s <= total; s++) {
            answer = (answer + ways[s]) % MOD;
        }
        return (int)(answer * ((zeros + 1) % MOD) % MOD);
    }
};
