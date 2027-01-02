#include <string>
using namespace std;

class Solution {
public:
    string subStrHash(string s, int power, int modulo, int k, int hashValue) {
        int n = s.size();
        for (int start = 0; start + k <= n; start++) {
            long long h = 0, weight = 1;
            for (int t = 0; t < k; t++) {
                if (t > 0) weight = weight * power % modulo;  // each letter weighs power times the one before it
                int at = start + t;
                int value = s[at] - 'a' + 1;
                long long share = value * weight % modulo;
                h = (h + share) % modulo;
            }
            if (h == hashValue) return s.substr(start, k);
        }
        return "";
    }
};
