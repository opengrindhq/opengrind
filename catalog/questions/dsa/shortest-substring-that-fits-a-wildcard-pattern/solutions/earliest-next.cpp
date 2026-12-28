#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestMatchingSubstring(string s, string p) {
        const int NONE = INT_MAX;
        size_t firstStar = p.find('*');
        size_t secondStar = p.find('*', firstStar + 1);
        string first = p.substr(0, firstStar);
        string middle = p.substr(firstStar + 1, secondStar - firstStar - 1);
        string last = p.substr(secondStar + 1);
        int n = s.size();
        vector<bool> firsts = occurrences(s, first);
        vector<bool> middles = occurrences(s, middle);
        vector<bool> lasts = occurrences(s, last);

        // nextMiddle[q] is the earliest copy of middle that begins at q or later.
        // nextLast is the same for last.
        vector<int> nextMiddle(n + 2, NONE);
        vector<int> nextLast(n + 2, NONE);
        for (int q = n; q >= 0; q--) {
            nextMiddle[q] = middles[q] ? q : nextMiddle[q + 1];
            nextLast[q] = lasts[q] ? q : nextLast[q + 1];
        }

        int best = NONE;
        for (int i = 0; i <= n; i++) {
            if (!firsts[i]) continue;
            int afterFirst = i + (int)first.size();
            int j = nextMiddle[afterFirst];
            if (j == NONE) continue;
            int afterMiddle = j + (int)middle.size();
            int k = nextLast[afterMiddle];
            if (k == NONE) continue;
            int length = k + (int)last.size() - i;
            best = min(best, length);
        }
        return best == NONE ? -1 : best;
    }

private:
    // hits[q] is true when a copy of piece begins at place q of text.
    static vector<bool> occurrences(const string& text, const string& piece) {
        int n = text.size(), m = piece.size();
        vector<bool> hits(n + 2, false);
        if (m == 0) {
            // An empty piece fits at every place, the end of the text included.
            for (int q = 0; q <= n; q++) hits[q] = true;
            return hits;
        }

        // fail[t]: how many of the last letters of piece[0..t] also begin the piece, but not all t + 1.
        vector<int> fail(m, 0);
        int front = 0;
        for (int t = 1; t < m; t++) {
            while (front > 0 && piece[t] != piece[front]) front = fail[front - 1];
            if (piece[t] == piece[front]) front++;
            fail[t] = front;
        }

        int kept = 0;
        for (int place = 0; place < n; place++) {
            int before = kept;
            int matched = before;
            while (matched > 0 && text[place] != piece[matched]) matched = fail[matched - 1];
            if (text[place] == piece[matched]) matched++;
            // The next copy may begin inside a full one, so keep the letters that can belong to both.
            kept = matched == m ? fail[m - 1] : matched;
            int start = place - matched + 1;
            if (matched == m) hits[start] = true;
        }
        return hits;
    }
};
