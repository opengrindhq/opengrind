#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int calculate(string s) {
        long long result = 0, number = 0;
        int sign = 1;
        vector<pair<long long, int>> saved;  // (total, sign) of each group that is still open
        for (char c : s) {
            if (c >= '0' && c <= '9') {
                number = number * 10 + (c - '0');
            } else if (c == '+' || c == '-') {
                result += sign * number;
                number = 0;
                sign = c == '+' ? 1 : -1;
            } else if (c == '(') {
                saved.push_back({result, sign});
                result = 0;
                sign = 1;
            } else if (c == ')') {
                result += sign * number;
                number = 0;
                pair<long long, int> outer = saved.back();
                saved.pop_back();
                result = outer.first + outer.second * result;
            }
        }
        return (int)(result + sign * number);
    }
};
