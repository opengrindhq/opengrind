#include <string>
#include <cctype>
using namespace std;

class Solution {
public:
    char kthCharacter(string s, long long k) {
        long long total = 0;
        size_t i = 0, n = s.size();
        while (i < n) {
            size_t j = i;
            while (j < n && isalpha((unsigned char)s[j])) j++;
            string sub = s.substr(i, j - i);
            size_t e = j;
            while (e < n && isdigit((unsigned char)s[e])) e++;
            long long count = stoll(s.substr(j, e - j));
            i = e;
            long long block = (long long)sub.size() * count;
            if (k <= total + block) return sub[(k - total - 1) % (long long)sub.size()];
            total += block;
        }
        return '?';
    }
};
