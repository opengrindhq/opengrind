#include <string>
#include <vector>
using namespace std;

class Solution {
    string s;
    long long goal;
    vector<string> found;

    // value: the total so far; last: the last term, which a '*' replaces with its product.
    void extend(int start, const string& expr, long long value, long long last) {
        if (start == (int)s.size()) {
            if (value == goal) found.push_back(expr);
            return;
        }
        for (int end = start + 1; end <= (int)s.size(); end++) {
            string digits = s.substr(start, end - start);
            if (digits.size() > 1 && digits[0] == '0') break;
            long long operand = stoll(digits);
            if (start == 0) {
                extend(end, digits, operand, operand);
            } else {
                long long plus = value + operand;
                long long minus = value - operand;
                long long rest = value - last; // the total without its last term
                long long product = last * operand;
                long long times = rest + product;
                extend(end, expr + "+" + digits, plus, operand);
                extend(end, expr + "-" + digits, minus, -operand);
                extend(end, expr + "*" + digits, times, product);
            }
        }
    }

public:
    vector<string> addOperators(string num, int target) {
        s = num;
        goal = target;
        found.clear();
        extend(0, "", 0, 0);
        return found;
    }
};
