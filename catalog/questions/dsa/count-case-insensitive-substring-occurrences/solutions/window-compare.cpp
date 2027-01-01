#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countOccurrences(const string& parent, const string& sub) {
        string p = parent, s = sub;
        for (char& c : p) c = tolower(c);
        for (char& c : s) c = tolower(c);
        int m = s.size();
        int last = (int)p.size() - m; // the last start that leaves room for s
        int count = 0;
        for (int start = 0; start <= last; start++) {
            string piece = p.substr(start, m);
            if (piece == s) count++;
        }
        return count;
    }
};
