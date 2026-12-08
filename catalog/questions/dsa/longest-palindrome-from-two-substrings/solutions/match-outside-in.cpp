#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // starts[i]: longest palindrome beginning at i. ends[j + 1]: longest palindrome ending at j.
    static void reach(const string& word, vector<int>& starts, vector<int>& ends) {
        int n = word.size();
        starts.assign(n + 1, 0);
        ends.assign(n + 1, 0);
        for (int centre = 0; centre < 2 * n - 1; centre++) {
            int left = centre / 2, right = (centre + 1) / 2;
            while (left >= 0 && right < n && word[left] == word[right]) {
                int length = right - left + 1;
                starts[left] = max(starts[left], length);
                ends[right + 1] = max(ends[right + 1], length);
                left--;
                right++;
            }
        }
    }

public:
    int longestJoinedPalindrome(string s, string t) {
        int n = s.size(), m = t.size();
        vector<int> startsS, endsS, startsT, endsT;
        reach(s, startsS, endsS);
        reach(t, startsT, endsT);
        int best = 0;
        for (int v : startsS) best = max(best, v);
        for (int v : endsT) best = max(best, v);

        vector<vector<int>> fromT(m);
        for (int e = 0; e < m; e++) {
            int top = min(n, e + 1);
            fromT[e].assign(1, 0);
            for (int p = 1; p <= top; p++)
                fromT[e].push_back(max(fromT[e].back(), 2 * p + endsT[e - p + 1]));
        }

        vector<int> run(m + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            int topS = min(m, n - i);
            vector<int> fromS(1, 0);
            for (int q = 1; q <= topS; q++)
                fromS.push_back(max(fromS.back(), 2 * q + startsS[i + q]));
            vector<int> nxt(m + 1, 0);
            for (int e = 0; e < m; e++) {
                if (s[i] == t[e]) {
                    int length = run[e] + 1;
                    nxt[e + 1] = length;
                    best = max(best, max(fromT[e][length], fromS[length]));
                }
            }
            run = nxt;
        }
        return best;
    }
};
