#include <map>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    int beautifulNumbers(int l, int r) {
        return (int)(countUpto(r) - countUpto(l - 1));
    }

private:
    long long countUpto(long long x) {
        string digits = to_string(x);
        // Numbers already below the bound, keyed by (digit sum, digit product).
        map<pair<int, long long>, long long> freeCounts;
        int ts = 0;
        long long tp = 1;
        for (char ch : digits) {
            int bound = ch - '0';
            map<pair<int, long long>, long long> nxt;
            for (auto& entry : freeCounts) {
                int s = entry.first.first;
                long long p = entry.first.second;
                for (int d = 0; d < 10; d++) {
                    pair<int, long long> key = (s || d) ? make_pair(s + d, p * d) : make_pair(0, 1LL);
                    nxt[key] += entry.second;
                }
            }
            for (int d = 0; d < bound; d++) {
                pair<int, long long> key = (ts || d) ? make_pair(ts + d, tp * d) : make_pair(0, 1LL);
                nxt[key] += 1;
            }
            if (ts || bound) {
                ts += bound;
                tp *= bound;
            }
            freeCounts.swap(nxt);
        }
        long long total = (ts > 0 && tp % ts == 0) ? 1 : 0;
        for (auto& entry : freeCounts) {
            int s = entry.first.first;
            long long p = entry.first.second;
            if (s > 0 && p % s == 0) total += entry.second;
        }
        return total;
    }
};
