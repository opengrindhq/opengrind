#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int minimizedStringLength(string s) {
        set<char> seen(s.begin(), s.end());
        return (int)seen.size();
    }
};
