#include <string>
using namespace std;

class Solution {
public:
    string removeKdigits(string num, int k) {
        for (int round = 0; round < k; ++round) {
            size_t i = 0;
            while (i + 1 < num.size() && num[i] <= num[i + 1]) ++i;
            num = num.substr(0, i) + num.substr(i + 1);
        }
        size_t start = 0;
        while (start < num.size() && num[start] == '0') ++start;
        return start == num.size() ? "0" : num.substr(start);
    }
};
