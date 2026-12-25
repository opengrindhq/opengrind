#include <string>
using namespace std;

class Solution {
public:
    bool hasAllCodes(string s, int k) {
        for (int value = 0; value < (1 << k); value++) {
            string code(k, '0');
            for (int b = 0; b < k; b++) {
                if ((value >> b) & 1) code[k - 1 - b] = '1';
            }
            size_t at = s.find(code);
            if (at == string::npos) return false;
        }
        return true;
    }
};
