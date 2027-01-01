#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool digitCount(string num) {
        vector<int> counts(10, 0);
        for (char ch : num) {
            int digit = ch - '0';
            counts[digit]++;
        }
        for (int i = 0; i < (int)num.size(); i++) {
            int need = num[i] - '0';
            int count = counts[i];
            if (count != need) {
                return false;
            }
        }
        return true;
    }
};
