#include <string>
using namespace std;

class Solution {
public:
    string subStrHash(string s, int power, int modulo, int k, int hashValue) {
        auto value = [&](int i) { return (long long)(s[i] - 'a' + 1); };
        int start = (int)s.size() - k;
        // Hash the last window in full, from its last letter back to its first.
        long long h = 0;
        for (int t = k - 1; t >= 0; t--) h = (h * power + value(start + t)) % modulo;
        // Weight of a window's last letter, the one that leaves when the window moves left.
        long long top = 1;
        for (int t = 1; t < k; t++) top = top * power % modulo;
        int found = -1;
        for (int i = start; i >= 0; i--) {
            if (i < start) {
                int leaving = i + k;
                long long lost = value(leaving), gained = value(i);
                long long share = lost * top % modulo;
                long long kept = (h - share + modulo) % modulo;  // h - share can be below zero
                long long rolled = kept * power + gained;
                h = rolled % modulo;
            }
            if (h == hashValue) found = i;  // a later match starts further left, so it replaces this one
        }
        return found >= 0 ? s.substr(found, k) : "";
    }
};
