#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string solveEquation(string equation) {
        size_t split = equation.find('=');
        long long leftX = 0, leftPlain = 0, rightX = 0, rightPlain = 0;
        readSide(equation.substr(0, split), leftX, leftPlain);
        readSide(equation.substr(split + 1), rightX, rightPlain);
        // Take the right side's x terms, then the left side's plain number, away from both sides.
        long long xCoef = leftX - rightX;
        long long plain = rightPlain - leftPlain;
        if (xCoef == 0) return plain == 0 ? "Infinite solutions" : "No solution";
        long long x = plain / xCoef;
        return "x=" + to_string(x);
    }

private:
    // Adds the x coefficients and the plain numbers of one side into the two totals.
    void readSide(const string& side, long long& xTotal, long long& plainTotal) {
        size_t i = 0;
        while (i < side.size()) {
            long long sign = 1;
            if (side[i] == '+' || side[i] == '-') {
                if (side[i] == '-') sign = -1;
                i++;
            }
            size_t start = i;
            while (i < side.size() && isdigit(static_cast<unsigned char>(side[i]))) i++;
            // A bare x is one x.
            long long value = (i > start) ? stoll(side.substr(start, i - start)) : 1;
            if (i < side.size() && side[i] == 'x') {
                xTotal += sign * value;
                i++;
            } else {
                plainTotal += sign * value;
            }
        }
    }
};
