#include <string>
#include <vector>
using namespace std;

class Solution {
    static bool hasLeadingZero(const string& expr) {
        for (int i = 0; i + 1 < (int)expr.size(); i++) {
            bool startsNumber = i == 0 || !isdigit(expr[i - 1]);
            if (startsNumber && expr[i] == '0' && isdigit(expr[i + 1])) return true;
        }
        return false;
    }

    // Reads the expression term by term: a '*' stays inside the term, a '+' or '-' ends it.
    static long long evaluate(const string& expr) {
        long long sum = 0, term = 1, number = 0;
        int sign = 1;
        for (char c : expr) {
            if (isdigit(c)) {
                number = number * 10 + (c - '0');
                continue;
            }
            term *= number;
            number = 0;
            if (c != '*') {
                sum += sign * term;
                term = 1;
                sign = c == '+' ? 1 : -1;
            }
        }
        return sum + sign * term * number;
    }

public:
    vector<string> addOperators(string num, int target) {
        const string signs[] = {"", "+", "-", "*"};
        vector<string> found;
        int gaps = (int)num.size() - 1;
        long long total = 1LL << (2 * gaps);
        // Written in base 4, choice has one digit for each gap: nothing, +, - or *.
        for (long long choice = 0; choice < total; choice++) {
            string expr(1, num[0]);
            for (int gap = 0; gap < gaps; gap++) {
                expr += signs[(choice >> (2 * (gaps - 1 - gap))) & 3];
                expr += num[gap + 1];
            }
            if (hasLeadingZero(expr)) continue;
            long long value = evaluate(expr);
            if (value == target) found.push_back(expr);
        }
        return found;
    }
};
