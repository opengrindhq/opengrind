#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int minChanges(string s) {
        if (s.size() > 26) return -1;
        set<char> seen(s.begin(), s.end());
        return (int)s.size() - (int)seen.size();
    }
};
