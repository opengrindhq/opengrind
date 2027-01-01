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
        for (int j = 0; j < n; j++) {
            pw1[j + 1] = pw1[j] * BASE % MOD1;
            pw2[j + 1] = pw2[j] * BASE % MOD2;
        }
        vector<long long> hs1 = prefixNumbers(s, MOD1), hs2 = prefixNumbers(s, MOD2);
        vector<long long> hu1 = prefixNumbers(u, MOD1), hu2 = prefixNumbers(u, MOD2);

        // The two numbers of u itself, then of u with positions k and k + 1 swapped.
        vector<long long> first = {hu1[m]}, second = {hu2[m]};
        unordered_set<long long> targets = {first[0] * MOD2 + second[0]};
        for (int k = 0; k + 1 < m; k++) {
            long long swapped = (unsigned char)u[k + 1] * BASE + (unsigned char)u[k];
            long long before = cut(hu1, pw1, MOD1, 0, k) * pw1[m - k];
            long long pair = swapped * pw1[m - k - 2];
            long long after = cut(hu1, pw1, MOD1, k + 2, m);
            first.push_back((before + pair + after) % MOD1);

            long long before2 = cut(hu2, pw2, MOD2, 0, k) * pw2[m - k];
            long long pair2 = swapped * pw2[m - k - 2];
            long long after2 = cut(hu2, pw2, MOD2, k + 2, m);
            second.push_back((before2 + pair2 + after2) % MOD2);
            targets.insert(first[k + 1] * MOD2 + second[k + 1]);
        }

        int count = 0;
        for (int i = 0; i + m <= n; i++) {
            long long window1 = cut(hs1, pw1, MOD1, i, i + m);
            long long window2 = cut(hs2, pw2, MOD2, i, i + m);
            if (targets.count(window1 * MOD2 + window2)) count++;
        }
        return count;
    }

private:
    vector<long long> prefixNumbers(const string& text, long long mod) {
        vector<long long> h(text.size() + 1, 0);
        for (size_t i = 0; i < text.size(); i++) h[i + 1] = (h[i] * BASE + (unsigned char)text[i]) % mod;
        return h;
    }

    // The number of the letters from l up to, not including, r.
    long long cut(const vector<long long>& h, const vector<long long>& pw, long long mod, int l, int r) {
        return ((h[r] - h[l] * pw[r - l]) % mod + mod) % mod;
    }
};
