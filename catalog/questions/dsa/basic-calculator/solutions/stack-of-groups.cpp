#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int calculate(string s) {
        long long total = 0, number = 0;
        int sign = 1;
        vector<pair<long long, int>> saved;  // (total, sign) in front of each group that is still open
        for (char c : s) {
            if (c >= '0' && c <= '9') {
                number = number * 10 + (c - '0');
            } else if (c == '+' || c == '-') {
                total += sign * number;
                number = 0;
                sign = c == '+' ? 1 : -1;
            } else if (c == '(') {
                saved.push_back({total, sign});
                total = 0;
                sign = 1;
            } else if (c == ')') {
                long long group = total + sign * number;
                number = 0;
                long long before = saved.back().first;
                int front = saved.back().second;
                saved.pop_back();
                total = before + front * group;
            }
        }
        return (int)(total + sign * number);
    }
};
