#include <string>
using namespace std;

class Solution {
public:
    string removeTrailingZeros(string num) {
        int end = num.size();
        while (end > 1 && num[end - 1] == '0') end--;
        return num.substr(0, end);
    }
};
