#include <string>
using namespace std;

class Solution {
public:
    string squarePattern(int n) {
        string digit = to_string(n);
        string out;
        for (int r = 0; r < n; r++) {
            if (r > 0) out += '\n';
            for (int c = 0; c < n; c++) out += digit;
        }
        return out;
    }
};
