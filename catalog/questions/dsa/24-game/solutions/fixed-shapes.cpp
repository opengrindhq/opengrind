#include <cmath>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool judgePoint24(vector<int>& cards) {
        const string signs = "+-*/";
        for (int i = 0; i < 4; i++) {
            for (int j = 0; j < 4; j++) {
                for (int k = 0; k < 4; k++) {
                    if (i == j || i == k || j == k) continue;
                    // The four positions add up to 6, so the last one is what the first three leave.
                    double w = cards[i], x = cards[j], y = cards[k], z = cards[6 - i - j - k];
                    for (char op1 : signs) {
                        for (char op2 : signs) {
                            for (char op3 : signs) {
                                // The five ways to bracket four numbers, in order.
                                vector<double> shapes = {
                                    apply(apply(apply(w, op1, x), op2, y), op3, z),
                                    apply(apply(w, op1, apply(x, op2, y)), op3, z),
                                    apply(apply(w, op1, x), op2, apply(y, op3, z)),
                                    apply(w, op1, apply(apply(x, op2, y), op3, z)),
                                    apply(w, op1, apply(x, op2, apply(y, op3, z))),
                                };
                                for (double value : shapes) {
                                    if (fabs(value - 24) < 1e-6) return true;
                                }
                            }
                        }
                    }
                }
            }
        }
        return false;
    }

private:
    double apply(double left, char op, double right) {
        if (op == '+') return left + right;
        if (op == '-') return left - right;
        if (op == '*') return left * right;
        // Dividing by zero gives "not a number", which stays that way and never equals 24.
        if (fabs(right) < 1e-9) return NAN;
        return left / right;
    }
};
