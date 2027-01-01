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
            ways.assign(total + 1, 0);
            for (int s = 0; s <= total; s++) {
                // Try every number of copies. The values before this one must make what is left.
                long long made = 0;
                for (int copies = 0; copies <= count; copies++) {
                    int left = s - copies * value;
                    if (left < 0) {
                        break;
                    }
                    made += before[left];
                }
                made %= MOD;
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
