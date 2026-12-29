#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countReachable(string s, int k) {
        const int MOD = 1000000007;
        int n = s.size();
        int windows = n - k + 1;
        // Each string is kept as an integer: string position j is bit n - 1 - j.
        // 64 bits are enough for the short strings this search can finish.
        long long start = 0;
        for (char letter : s) start = start * 2 + (letter - '0');
        vector<long long> masks;
        for (int i = 0; i < windows; i++) masks.push_back(((1LL << k) - 1) << (n - k - i));
        unordered_set<long long> seen = {start};
        vector<long long> frontier = {start};
        while (!frontier.empty()) {
            long long state = frontier.back();
            frontier.pop_back();
            for (long long mask : masks) {
                long long nxt = state ^ mask;
                if (seen.insert(nxt).second) frontier.push_back(nxt);
            }
        }
        return seen.size() % MOD;
    }
};
