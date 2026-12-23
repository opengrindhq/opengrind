#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int calculate(string s) {
        s += '+';
        vector<int> terms;
        int number = 0;
        char op = '+';
        for (char ch : s) {
            if (ch == ' ') continue;
            if (ch >= '0' && ch <= '9') {
                number = number * 10 + (ch - '0');
                continue;
            }
            if (op == '+') {
                terms.push_back(number);
            } else if (op == '-') {
                terms.push_back(-number);
            } else if (op == '*') {
                terms.back() *= number;
            } else {
                terms.back() /= number;  // C++ integer division truncates toward zero
            }
            op = ch;
            number = 0;
        }
        int total = 0;
        for (int term : terms) total += term;
        return total;
    }
};
