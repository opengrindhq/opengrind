#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string removeOccurrences(string s, string part) {
        string out;
        int m = part.size();
        for (char ch : s) {
            out.push_back(ch);
            // A copy is complete only when its last letter lands, so look at the top m letters (or all, if fewer).
            int start = max(0, (int)out.size() - m);
            string top = out.substr(start);
            if (top == part) {
                out.resize(start);
            }
        }
        return out;
    }
};
