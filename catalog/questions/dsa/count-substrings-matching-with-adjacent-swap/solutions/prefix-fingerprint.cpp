#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

const long long MOD1 = 67108859LL;
const long long MOD2 = 33554393LL;
const long long BASE = 131LL;

class Solution {
public:
    int countMatches(const string& s, const string& u) {
        int n = s.size(), m = u.size();
        vector<long long> pw1(n + 1, 1), pw2(n + 1, 1);
        for (int i = 0; i < n; i++) {
            pw1[i + 1] = pw1[i] * BASE % MOD1;
            pw2[i + 1] = pw2[i] * BASE % MOD2;
        }
        vector<long long> hs1 = prefixHash(s, MOD1), hs2 = prefixHash(s, MOD2);
        vector<long long> hu1 = prefixHash(u, MOD1), hu2 = prefixHash(u, MOD2);
        unordered_set<long long> targets;
        targets.insert(get(hu1, pw1, MOD1, 0, m) * MOD2 + get(hu2, pw2, MOD2, 0, m));
        for (int k = 0; k + 1 < m; k++) {
            long long a = (unsigned char)u[k + 1], b = (unsigned char)u[k];
            long long t1 = (get(hu1, pw1, MOD1, 0, k) * pw1[m - k] + (a * BASE + b) * pw1[m - k - 2] + get(hu1, pw1, MOD1, k + 2, m)) % MOD1;
            long long t2 = (get(hu2, pw2, MOD2, 0, k) * pw2[m - k] + (a * BASE + b) * pw2[m - k - 2] + get(hu2, pw2, MOD2, k + 2, m)) % MOD2;
            targets.insert(t1 * MOD2 + t2);
        }
        int count = 0;
        for (int i = 0; i + m <= n; i++) {
            long long key = get(hs1, pw1, MOD1, i, i + m) * MOD2 + get(hs2, pw2, MOD2, i, i + m);
            if (targets.count(key)) count++;
        }
        return count;
    }

private:
    vector<long long> prefixHash(const string& t, long long mod) {
        vector<long long> h(t.size() + 1, 0);
        for (size_t i = 0; i < t.size(); i++) h[i + 1] = (h[i] * BASE + (unsigned char)t[i]) % mod;
        return h;
    }

    long long get(const vector<long long>& h, const vector<long long>& pw, long long mod, int l, int r) {
        return ((h[r] - h[l] * pw[r - l]) % mod + mod) % mod;
    }
};
