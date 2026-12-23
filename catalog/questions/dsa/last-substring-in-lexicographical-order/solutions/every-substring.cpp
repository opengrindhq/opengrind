#include <string>
using namespace std;

class Solution {
public:
    string lastSubstring(string s) {
        int n = s.size();
        string best = "";
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                string piece = s.substr(start, end - start);
                if (piece > best) best = piece;
            }
        }
        return best;
    }
};
