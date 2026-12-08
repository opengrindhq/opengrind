#include <algorithm>
#include <queue>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestRepeating(string s, string queryCharacters, vector<int>& queryIndices) {
        int n = s.size();
        const int B = 256;
        vector<char> chars(s.begin(), s.end());
        vector<unsigned char> bnd(n + 1, 0), blk(n / B + 1, 0);
        bnd[0] = 1;
        bnd[n] = 1;
        for (int j = 1; j < n; j++)
            if (chars[j] != chars[j - 1]) bnd[j] = 1;
        int nb = n / B + 1;
        for (int b = 0; b < nb; b++)
            for (int j = b * B; j < min((b + 1) * B, n + 1); j++)
                if (bnd[j]) {
                    blk[b] = 1;
                    break;
                }
        vector<int> freq(n + 2, 0);
        int st0 = 0;
        for (int j = 1; j <= n; j++)
            if (bnd[j]) {
                freq[j - st0]++;
                st0 = j;
            }
        priority_queue<int> heap;
        for (int L = 1; L <= n; L++)
            if (freq[L] > 0) heap.push(L);

        auto prevMarker = [&](int i) {
            int b = i / B;
            for (int j = i; j >= b * B; j--)
                if (bnd[j]) return j;
            for (int bb = b - 1; bb >= 0; bb--)
                if (blk[bb]) {
                    for (int j = min((bb + 1) * B, n + 1) - 1; j >= bb * B; j--)
                        if (bnd[j]) return j;
                }
            return 0;
        };

        auto nextMarker = [&](int i) {
            int j = i + 1;
            int b = j / B;
            int end = min((b + 1) * B, n + 1);
            for (int t = j; t < end; t++)
                if (bnd[t]) return t;
            for (int bb = b + 1; bb < nb; bb++)
                if (blk[bb]) {
                    int e = min((bb + 1) * B, n + 1);
                    for (int t = bb * B; t < e; t++)
                        if (bnd[t]) return t;
                }
            return n;
        };

        auto setMarker = [&](int j, unsigned char v) {
            bnd[j] = v;
            int bb = j / B;
            blk[bb] = 0;
            for (int t = bb * B; t < min((bb + 1) * B, n + 1); t++)
                if (bnd[t]) {
                    blk[bb] = 1;
                    break;
                }
        };

        auto runsTouching = [&](int lo, int hi) {
            vector<pair<int, int>> res;
            int st = prevMarker(lo);
            while (st <= hi) {
                int en = nextMarker(st);
                res.push_back({st, en});
                if (en >= n) break;
                st = en;
            }
            return res;
        };

        vector<int> answers;
        for (size_t q = 0; q < queryIndices.size(); q++) {
            int i = queryIndices[q];
            char ch = queryCharacters[q];
            if (chars[i] != ch) {
                int lo = i > 0 ? i - 1 : 0;
                int hi = i + 1 < n ? i + 1 : n - 1;
                for (auto& run : runsTouching(lo, hi)) freq[run.second - run.first]--;
                chars[i] = ch;
                if (i >= 1) setMarker(i, chars[i] != chars[i - 1]);
                if (i + 1 <= n - 1) setMarker(i + 1, chars[i + 1] != chars[i]);
                for (auto& run : runsTouching(lo, hi)) {
                    int L = run.second - run.first;
                    if (freq[L] == 0) heap.push(L);
                    freq[L]++;
                }
            }
            while (freq[heap.top()] == 0) heap.pop();
            answers.push_back(heap.top());
        }
        return answers;
    }
};
