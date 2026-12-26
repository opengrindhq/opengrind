#include <string>
#include <vector>
#include <cctype>
using namespace std;

class Solution {
public:
    char kthCharacter(string s, long long k) {
        vector<string> parts;
        size_t i = 0, n = s.size();
        while (i < n) {
            size_t j = i;
            while (j < n && isalpha((unsigned char)s[j])) j++;
            size_t e = j;
            while (e < n && isdigit((unsigned char)s[e])) e++;
            string letters = s.substr(i, j - i);
            long long count = stoll(s.substr(j, e - j));
            string part;
            for (long long copy = 0; copy < count; copy++) part += letters;
            parts.push_back(part);
            i = e;
        }
        string text;
        for (const string& part : parts) text += part;
        return text[k - 1];
    }
};
