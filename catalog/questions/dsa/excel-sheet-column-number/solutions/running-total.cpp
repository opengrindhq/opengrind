#include <string>
using namespace std;

class Solution {
public:
    int titleToNumber(string columnTitle) {
        long long total = 0;
        for (char ch : columnTitle) {
            total = total * 26 + (ch - 'A' + 1);
        }
        return (int)total;
    }
};
