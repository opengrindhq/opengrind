#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubMultisets(vector<int>& nums, int l, int r) {
        const long long MOD = 1000000007LL;
        map<int, int> counts;
        int total = 0;
        for (int x : nums) {
            counts[x]++;
            total += x;
        }
        long long zeros = counts.count(0) ? counts[0] : 0;
        counts.erase(0);
        // With no values there is one way to make 0, the empty sub-multiset, and no way to make anything else.
        vector<long long> noValues(total + 1, 0);
        noValues[0] = 1;
        // ways[s] counts the sub-multisets of the values handled so far whose sum is s.
        vector<long long> ways = noValues;
        for (auto& [value, count] : counts) {
            vector<long long> before = ways;
            // running[s] adds before[s], before[s - value], before[s - 2 * value], and so on.
            vector<long long> running(total + 1, 0);
            ways.assign(total + 1, 0);
            long long step = (long long)(count + 1) * value;
            for (int s = 0; s <= total; s++) {
                int near = s - value;
                long long sofar = (before[s] + (near >= 0 ? running[near] : 0LL)) % MOD;
                running[s] = sofar;
                // The boxes from s - step back would need more than count copies, so take them off.
                long long far = s - step;
                long long extra = far >= 0 ? running[far] : 0LL;
                long long made = (sofar - extra + MOD) % MOD;
                ways[s] = made;
            }
        }
        // Each zero can be in or out without changing the sum: zeros + 1 choices.
        long long answer = 0;
        for (int s = l; s <= r && s <= total; s++) {
            answer = (answer + ways[s]) % MOD;
        }
        answer = answer * (zeros + 1) % MOD;
        return (int)answer;
    }
};
