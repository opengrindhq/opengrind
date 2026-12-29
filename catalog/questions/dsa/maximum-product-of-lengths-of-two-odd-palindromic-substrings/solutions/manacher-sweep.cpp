#include <algorithm>
#include <deque>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxProduct(string s) {
        int n = s.size();
        vector<long long> left = bestPrefix(s);
        string reversed(s.rbegin(), s.rend());
        vector<long long> right = bestPrefix(reversed);
        long long best = 0;
        for (int j = 0; j + 1 < n; j++) {
            // The first piece stays in s[0..j]. The second stays in s[j+1..n-1], the first n - 1 - j letters read backwards.
            int back = n - 2 - j;
            long long product = left[j] * right[back];
            best = max(best, product);
        }
        return best;
    }

private:
    // out[e]: the longest odd palindrome lying entirely inside text[0..e]
    vector<long long> bestPrefix(const string& text) {
        int m = text.size();
        // spread[c]: how many odd palindromes are centred at c. The longest covers spread[c] - 1 letters on each side.
        vector<int> spread(m, 0);
        // text[lo..hi]: the palindrome found so far that ends furthest right
        int lo = 0, hi = -1;
        for (int i = 0; i < m; i++) {
            int known = 1;
            if (i <= hi) {
                int mirror = lo + hi - i;
                int copied = spread[mirror], room = hi - i + 1;
                known = min(copied, room);
            }
            int k = known;
            while (i - k >= 0 && i + k < m && text[i - k] == text[i + k]) k++;
            spread[i] = k;
            int first = i - k + 1, last = i + k - 1;
            if (last > hi) {
                lo = first;
                hi = last;
            }
        }

        // reach[c]: the last place that a palindrome centred at c covers
        vector<int> reach(m);
        for (int c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
        // The smallest centre that still reaches e gives the longest palindrome ending at e.
        deque<int> window;
        vector<long long> out(m);
        for (int e = 0; e < m; e++) {
            window.push_back(e);
            while (reach[window.front()] < e) window.pop_front();
            int center = window.front();
            int start = 2 * center - e;
            long long length = e - start + 1;
            long long top = e > 0 ? max(out[e - 1], length) : length;
            out[e] = top;
        }
        return out;
    }
};
