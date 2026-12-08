#include <string>
using namespace std;

class Solution {
public:
    string removeOccurrences(string s, string part) {
        string out;
        int m = part.size();
        for (char ch : s) {
            out.push_back(ch);
            int len = out.size();
            // A new copy can only end where the last character just landed, so check the top of the stack.
            if (len >= m && out[len - 1] == part[m - 1] && out.compare(len - m, m, part) == 0) {
                out.resize(len - m);
            }
        }
        return out;
    }
};
