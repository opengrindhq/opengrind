#include <string>
#include <cctype>
using namespace std;

class Solution {
public:
    char kthCharacter(string s, long long k) {
        long long before = 0;  // characters of the decrypted string that come before this piece
        size_t i = 0, n = s.size();
        while (i < n) {
            size_t j = i;
            while (j < n && isalpha((unsigned char)s[j])) j++;
            string letters = s.substr(i, j - i);
            size_t e = j;
            while (e < n && isdigit((unsigned char)s[e])) e++;
            long long count = stoll(s.substr(j, e - j));
            i = e;
            long long size = (long long)letters.size() * count;
            long long last = before + size;  // the piece's last position
            if (k <= last) {
                long long inside = k - before - 1;  // the piece's characters before position k
                long long place = inside % (long long)letters.size();
                return letters[place];
            }
            before = last;
        }
        return '?';
    }
};
