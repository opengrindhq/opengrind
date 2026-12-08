#include <string>
using namespace std;

class Solution {
public:
    string subStrHash(string s, int power, int modulo, int k, int hashValue) {
        long long p = power, m = modulo;
        int n = s.size();
        auto val = [&](int i) { return (long long)(s[i] - 'a' + 1); };
        // Weight of the last letter of a window: it is the one that leaves when the window slides left.
        long long top = 1;
        for (int t = 0; t < k - 1; t++) top = top * p % m;
        int start = n - k;
        // Hash of the last window, built from its last letter back to its first.
        long long h = 0;
        for (int t = k - 1; t >= 0; t--) h = (h * p + val(start + t)) % m;
        string answer;
        for (int i = start; i >= 0; i--) {
            if (h == hashValue) answer = s.substr(i, k);
            if (i > 0) {
                long long drop = (h - val(i + k - 1) * top % m + m) % m;
                h = (val(i - 1) + p * drop) % m;
            }
        }
        return answer;
    }
};
