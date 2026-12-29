#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumLength(string s) {
        while (true) {
            if (s.size() < 2 || s.front() != s.back()) return (int)s.size();
            char mark = s[0];
            if (count(s.begin(), s.end(), mark) == (int)s.size()) return 0;
            int first = 0;
            while (s[first] == mark) first++;
            int last = (int)s.size() - 1;
            while (s[last] == mark) last--;
            s = s.substr(first, last - first + 1);
        }
    }
};
