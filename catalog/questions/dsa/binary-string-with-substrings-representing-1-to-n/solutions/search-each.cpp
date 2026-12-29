#include <string>
using namespace std;

class Solution {
public:
    bool queryString(string s, int n) {
        for (int value = 1; value <= n; value++) {
            string piece;  // the spelling, with no leading zeros
            for (int rest = value; rest > 0; rest /= 2) piece.insert(piece.begin(), char('0' + rest % 2));
            size_t at = s.find(piece);
            if (at == string::npos) return false;
        }
        return true;
    }
};
