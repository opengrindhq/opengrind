#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool digitCount(string num) {
        vector<int> counts(10, 0);
        for (char ch : num) {
            counts[ch - '0']++;
        }
        for (int i = 0; i < (int)num.size(); i++) {
            if (counts[i] != num[i] - '0') {
                return false;
            }
        }
        return true;
    }
};
