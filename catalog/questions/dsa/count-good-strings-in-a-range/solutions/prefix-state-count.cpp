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
        for (int end = 1; end < m; end++) {
            while (matched > 0 && evil[end] != evil[matched]) matched = fail[matched - 1];
            if (evil[end] == evil[matched]) matched++;
            fail[end] = matched;
        }
        // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
        vector<vector<int>> step;
        for (int st = 0; st < m; st++) {
            int back = st > 0 ? fail[st - 1] : 0;  // the shorter match left when the next letter doesn't continue
            vector<int> row = st > 0 ? step[back] : vector<int>(26, 0);
            row[evil[st] - 'a'] = st + 1;
            step.push_back(row);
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
                char letter = bound[i];
                vector<long long> before = ways;
                vector<long long> carried(m, 0);  // strings that were already below, one letter longer
                for (int st = 0; st < m; st++) {
                    if (before[st] == 0) continue;
                    for (const auto& mv : moves[st]) {
                        carried[mv.first] = (carried[mv.first] + before[st] * mv.second) % MOD;
                    }
                }
                vector<long long> joined(m, 0);  // strings that go below the bound at this letter
                if (alive) {
                    int limit = letter - 'a';  // how many letters are smaller
                    for (int c = 0; c < limit; c++) {
                        int to = step[tight][c];
                        if (to < m) joined[to]++;
                    }
                    tight = step[tight][limit];
                    alive = tight < m;
                }
                vector<long long> after(m, 0);
                for (int st = 0; st < m; st++) after[st] = (carried[st] + joined[st]) % MOD;
                ways = after;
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
