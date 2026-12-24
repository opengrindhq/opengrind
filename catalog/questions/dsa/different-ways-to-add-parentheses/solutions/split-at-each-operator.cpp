#include <algorithm>
#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diffWaysToCompute(string expression) {
        if (all_of(expression.begin(), expression.end(), [](unsigned char c) { return isdigit(c) != 0; })) {
            return {stoi(expression)};
        }
        vector<int> results;
        for (int i = 0; i < (int)expression.size(); i++) {
            char ch = expression[i];
            if (ch != '+' && ch != '-' && ch != '*') continue;
            // The operator at i is the last one performed, so both sides are worked out on their own.
            vector<int> lefts = diffWaysToCompute(expression.substr(0, i));
            vector<int> rights = diffWaysToCompute(expression.substr(i + 1));
            for (int a : lefts) {
                for (int b : rights) {
                    int value = ch == '+' ? a + b : ch == '-' ? a - b : a * b;
                    results.push_back(value);
                }
            }
        }
        return results;
    }
};
