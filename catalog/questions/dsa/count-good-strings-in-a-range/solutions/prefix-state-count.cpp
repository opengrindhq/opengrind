#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findGoodStrings(int n, string s1, string s2, string evil) {
        const long long MOD = 1000000007LL;
        int m = evil.size();
        vector<int> fail(m, 0);
        int matched = 0;
        for (int i = 1; i < m; i++) {
            while (matched > 0 && evil[i] != evil[matched]) matched = fail[matched - 1];
            if (evil[i] == evil[matched]) matched++;
            fail[i] = matched;
        }
        // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
        vector<vector<int>> step(m, vector<int>(26, 0));
        for (int st = 0; st < m; st++) {
            for (int c = 0; c < 26; c++) {
                if (evil[st] == 'a' + c) {
                    step[st][c] = st + 1;
                } else if (st > 0) {
                    step[st][c] = step[fail[st - 1]][c];
                }
            }
        }
        // moves[st]: (next matched length, how many letters lead there), leaving out letters that finish evil.
        vector<vector<pair<int, long long>>> moves(m);
        for (int st = 0; st < m; st++) {
            map<int, long long> counts;
            for (int c = 0; c < 26; c++) {
                if (step[st][c] < m) counts[step[st][c]]++;
            }
            for (const auto& kv : counts) moves[st].push_back(make_pair(kv.first, kv.second));
        }
        // Returns {good strings of length n at most bound, whether bound itself is good}.
        auto countUpTo = [&](const string& bound) {
            vector<long long> ways(m, 0);
            int tight = 0;
            bool alive = true;
            for (int i = 0; i < n; i++) {
                vector<long long> nxt(m, 0);
                for (int st = 0; st < m; st++) {
                    if (ways[st] == 0) continue;
                    for (const auto& mv : moves[st]) {
                        nxt[mv.first] = (nxt[mv.first] + ways[st] * mv.second) % MOD;
                    }
                }
                if (alive) {
                    int limit = bound[i] - 'a';
                    for (int c = 0; c < limit; c++) {
                        int to = step[tight][c];
                        if (to < m) nxt[to] = (nxt[to] + 1) % MOD;
                    }
                    tight = step[tight][limit];
                    alive = tight < m;
                }
                ways = nxt;
            }
            long long total = 0;
            for (long long w : ways) total = (total + w) % MOD;
            if (alive) total = (total + 1) % MOD;
            return make_pair(total, alive);
        };
        auto upper = countUpTo(s2);
        auto lower = countUpTo(s1);
        long long answer = (upper.first - lower.first + (lower.second ? 1 : 0)) % MOD;
        if (answer < 0) answer += MOD;
        return (int)answer;
    }
};
