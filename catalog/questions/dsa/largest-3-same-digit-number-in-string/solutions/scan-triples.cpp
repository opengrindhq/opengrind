#include <string>
using namespace std;

class Solution {
public:
    string largestGoodInteger(string num) {
        string best;
        for (size_t i = 0; i + 2 < num.size(); i++) {
            string block = num.substr(i, 3);
            if (num[i] == num[i + 1] && num[i] == num[i + 2] && block > best) best = block;
        }
        return best;
    }
};
