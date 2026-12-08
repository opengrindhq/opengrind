#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    bool validWordAbbreviation(string word, string abbr) {
        long long i = 0;
        size_t j = 0;
        while (j < abbr.size()) {
            if (isdigit(abbr[j])) {
                if (abbr[j] == '0') return false;
                long long count = 0;
                while (j < abbr.size() && isdigit(abbr[j])) {
                    count = count * 10 + (abbr[j] - '0');
                    j++;
                }
                i += count;
            } else {
                if (i >= (long long)word.size() || word[i] != abbr[j]) return false;
                i++;
                j++;
            }
        }
        return i == (long long)word.size();
    }
};
