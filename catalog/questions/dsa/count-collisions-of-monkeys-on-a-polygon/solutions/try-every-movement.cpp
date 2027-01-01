#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int monkeyMove(int n) {
        const long long MOD = 1000000007LL;
        long long collisions = 0;
        for (long long moves = 0; moves < (1LL << n); moves++) {
            // Bit i of moves is 1 when monkey i steps clockwise.
            vector<int> clockwise(n), ends(n);
            for (int i = 0; i < n; i++) {
                clockwise[i] = (moves >> i) & 1;
                ends[i] = clockwise[i] ? (i + 1) % n : (i - 1 + n) % n;
            }
            bool crossed = false;
            for (int i = 0; i < n; i++) {
                int after = (i + 1) % n;
                if (clockwise[i] && !clockwise[after]) {
                    crossed = true;
                    break;
                }
            }
            int corners = (int)set<int>(ends.begin(), ends.end()).size();
            if (crossed || corners < n) collisions++;
        }
        return (int)(collisions % MOD);
    }
};
