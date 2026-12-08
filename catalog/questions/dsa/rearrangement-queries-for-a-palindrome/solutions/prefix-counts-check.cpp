#include <algorithm>
#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePalindromeQueries(string s, vector<vector<int>>& queries) {
        int n = s.size(), half = n / 2;
        // left[k][c]: count of letter c in s[0..k-1]; right[k][c]: count of c among their mirror partners.
        vector<array<int, 26>> left(half + 1), right(half + 1);
        vector<int> bad(half + 1, 0);
        left[0].fill(0);
        right[0].fill(0);
        for (int i = 0; i < half; i++) {
            char partner = s[n - 1 - i];
            left[i + 1] = left[i];
            right[i + 1] = right[i];
            left[i + 1][s[i] - 'a']++;
            right[i + 1][partner - 'a']++;
            bad[i + 1] = bad[i] + (s[i] != partner);
        }
        auto inRange = [&](const vector<array<int, 26>>& pre, int lo, int hi, int ch) {
            return lo < hi ? pre[hi][ch] - pre[lo][ch] : 0;
        };
        auto badIn = [&](int lo, int hi) { return lo < hi ? bad[hi] - bad[lo] : 0; };

        vector<bool> answer;
        for (auto& q : queries) {
            int aLo = q[0], aHi = q[1] + 1;
            int bLo = n - 1 - q[3], bHi = n - q[2];
            int xLo = max(aLo, bLo), xHi = min(aHi, bHi);
            int touched = badIn(aLo, aHi) + badIn(bLo, bHi) - badIn(xLo, xHi);
            if (touched != bad[half]) {
                answer.push_back(false);
                continue;
            }
            bool ok = true;
            for (int ch = 0; ch < 26 && ok; ch++) {
                int needA = inRange(left, aLo, aHi, ch) - inRange(right, aLo, aHi, ch) + inRange(right, xLo, xHi, ch);
                int needB = inRange(right, bLo, bHi, ch) - inRange(left, bLo, bHi, ch) + inRange(left, xLo, xHi, ch);
                if (needA != needB || needA < 0) ok = false;
            }
            answer.push_back(ok);
        }
        return answer;
    }
};
