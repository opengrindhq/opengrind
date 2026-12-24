#include <string>
using namespace std;

class Solution {
public:
    int countBinarySubstrings(string s) {
        int n = s.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 2; j <= n; j += 2) {
                int half = (j - i) / 2;
                string sub = s.substr(i, j - i);
                if (sub == string(half, '0') + string(half, '1') || sub == string(half, '1') + string(half, '0')) {
                    total++;
                }
            }
        }
        return total;
    }
};
