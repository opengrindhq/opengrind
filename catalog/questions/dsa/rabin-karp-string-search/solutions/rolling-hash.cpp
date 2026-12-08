#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findOccurrences(string text, string pattern) {
        int n = text.size(), m = pattern.size();
        vector<int> found;
        if (m > n) return found;
        const long long base = 256, mod = 1000000007LL;
        long long top = 1;
        for (int k = 1; k < m; k++) top = top * base % mod;
        long long target = 0, window = 0;
        for (char ch : pattern) target = (target * base + (unsigned char)ch) % mod;
        for (int k = 0; k < m; k++) window = (window * base + (unsigned char)text[k]) % mod;
        for (int i = 0; i <= n - m; i++) {
            if (window == target && text.compare(i, m, pattern) == 0) found.push_back(i);
            if (i + m < n) {
                long long out = (unsigned char)text[i] * top % mod;
                window = ((window - out + mod) % mod * base + (unsigned char)text[i + m]) % mod;
            }
        }
        return found;
    }
};
