#include <string>
using namespace std;

class Solution {
public:
    bool digitCount(string num) {
        for (int i = 0; i < (int)num.size(); i++) {
            int need = num[i] - '0';
            int count = 0;
            for (char ch : num) {
                if (ch - '0' == i) {
                    count++;
                }
            }
            if (count != need) {
                return false;
            }
        }
        return true;
    }
};
