#include <set>
#include <string>
using namespace std;

class Solution {
    static long long pow10Of(int k) {
        long long p = 1;
        for (int i = 0; i < k; i++) p *= 10;
        return p;
    }

public:
    string nearestPalindromic(string n) {
        int length = (int)n.size();
        long long x = stoll(n);
        int half = (length + 1) / 2;
        // The all-nines number one digit shorter, and the one-with-zeros number one digit longer.
        set<long long> candidates = {pow10Of(length - 1) - 1, pow10Of(length) + 1};
        long long prefix = stoll(n.substr(0, half));
        for (long long p = prefix - 1; p <= prefix + 1; p++) {
            string s = to_string(p);
            if ((int)s.size() != half) continue;
            string rest = (length % 2 == 1) ? s.substr(0, s.size() - 1) : s;
            string mirrored = s + string(rest.rbegin(), rest.rend());
            candidates.insert(stoll(mirrored));
        }
        candidates.erase(x);
        long long best = -1;
        for (long long c : candidates) {
            long long d = c > x ? c - x : x - c;
            long long bestDiff = best > x ? best - x : x - best;
            if (best < 0 || d < bestDiff || (d == bestDiff && c < best)) best = c;
        }
        return to_string(best);
    }
};
