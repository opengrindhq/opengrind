#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestMatchingSubstring(string s, string p) {
        size_t firstStar = p.find('*');
        size_t secondStar = p.find('*', firstStar + 1);
        string first = p.substr(0, firstStar);
        string middle = p.substr(firstStar + 1, secondStar - firstStar - 1);
        string last = p.substr(secondStar + 1);
        int n = s.size();
        const int NONE = INT_MAX;

        vector<bool> starts = occurrences(s, first);
        vector<int> nextMiddle = nextTable(occurrences(s, middle), n);
        vector<int> nextLast = nextTable(occurrences(s, last), n);

        int best = NONE;
        for (int i = 0; i <= n; i++) {
            if (!starts[i]) continue;
            int j = nextMiddle[i + first.size()];
            if (j == NONE) continue;
            int k = nextLast[j + middle.size()];
            if (k == NONE) continue;
            best = min(best, k + (int)last.size() - i);
        }
        return best == NONE ? -1 : best;
    }

private:
    // hits[q] is true when the pattern starts at position q of the text.
    static vector<bool> occurrences(const string& text, const string& pattern) {
        int n = text.size(), m = pattern.size();
        vector<bool> hits(n + 2, false);
        if (m == 0) {
            for (int q = 0; q <= n; q++) hits[q] = true;
            return hits;
        }
        vector<int> fail(m, 0);
        int k = 0;
        for (int q = 1; q < m; q++) {
            while (k && pattern[q] != pattern[k]) k = fail[k - 1];
            if (pattern[q] == pattern[k]) k++;
            fail[q] = k;
        }
        k = 0;
        for (int q = 0; q < n; q++) {
            while (k && text[q] != pattern[k]) k = fail[k - 1];
            if (text[q] == pattern[k]) k++;
            if (k == m) {
                hits[q - m + 1] = true;
                k = fail[k - 1];
            }
        }
        return hits;
    }

    // nxt[q] is the first start at or after q, or INT_MAX when there is none.
    static vector<int> nextTable(const vector<bool>& hits, int n) {
        vector<int> nxt(n + 2, INT_MAX);
        for (int q = n; q >= 0; q--) nxt[q] = hits[q] ? q : nxt[q + 1];
        return nxt;
    }
};
