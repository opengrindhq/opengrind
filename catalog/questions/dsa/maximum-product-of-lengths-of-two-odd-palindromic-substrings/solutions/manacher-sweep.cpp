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
            best = max(best, left[j] * right[n - 2 - j]);
        }
        return best;
    }

private:
    // out[i]: longest odd palindrome lying entirely inside text[0..i]
    vector<long long> bestPrefix(const string& text) {
        int m = text.size();
        vector<int> spread(m, 0);  // odd palindromes centred at c; the longest has radius spread[c] - 1
        int lo = 0, hi = -1;
        for (int i = 0; i < m; i++) {
            int k = i > hi ? 1 : min(spread[lo + hi - i], hi - i + 1);
            while (i - k >= 0 && i + k < m && text[i - k] == text[i + k]) k++;
            spread[i] = k;
            if (i + k - 1 > hi) {
                lo = i - k + 1;
                hi = i + k - 1;
            }
        }
        vector<int> reach(m);
        for (int c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
        vector<long long> out(m);
        deque<int> window;
        long long top = 0;
        for (int e = 0; e < m; e++) {
            window.push_back(e);
            while (reach[window.front()] < e) window.pop_front();
            top = max(top, 2LL * (e - window.front()) + 1);
            out[e] = top;
        }
        return out;
    }
};
