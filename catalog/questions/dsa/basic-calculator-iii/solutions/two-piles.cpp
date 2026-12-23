#include <string>
#include <vector>
#include <cctype>
using namespace std;

class Solution {
public:
    int calculate(string s) {
        vector<long long> nums;  // numbers waiting for an operator, the newest last
        vector<char> ops;        // operators and open brackets still waiting, the newest last
        size_t i = 0, n = s.size();
        while (i < n) {
            char c = s[i];
            if (isdigit((unsigned char)c)) {
                long long v = 0;
                while (i < n && isdigit((unsigned char)s[i])) {
                    v = v * 10 + (s[i] - '0');
                    i++;
                }
                nums.push_back(v);
                continue;
            }
            if (c == '(') {
                ops.push_back(c);
            } else if (c == ')') {
                while (ops.back() != '(') {
                    applyOp(nums, ops.back());
                    ops.pop_back();
                }
                ops.pop_back();
            } else {
                while (!ops.empty() && ops.back() != '(' && rankOf(ops.back()) >= rankOf(c)) {
                    applyOp(nums, ops.back());
                    ops.pop_back();
                }
                ops.push_back(c);
            }
            i++;
        }
        while (!ops.empty()) {
            applyOp(nums, ops.back());
            ops.pop_back();
        }
        return (int)nums.back();
    }

private:
    static int rankOf(char op) { return (op == '+' || op == '-') ? 1 : 2; }

    static void applyOp(vector<long long>& nums, char op) {
        long long b = nums.back();
        nums.pop_back();
        long long a = nums.back();
        nums.pop_back();
        long long value;
        if (op == '+') value = a + b;
        else if (op == '-') value = a - b;
        else if (op == '*') value = a * b;
        else value = a / b;  // C++ division already truncates toward zero
        nums.push_back(value);
    }
};
