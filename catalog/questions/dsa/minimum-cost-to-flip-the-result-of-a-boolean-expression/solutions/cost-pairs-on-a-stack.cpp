#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperationsToFlip(string expression) {
        // Each finished part: value, cost to make it 0, cost to make it 1.
        struct Part {
            int value, cost0, cost1;
        };
        vector<Part> parts;
        vector<char> ops;
        auto combine = [&]() {
            Part right = parts.back();
            parts.pop_back();
            Part left = parts.back();
            parts.pop_back();
            char op = ops.back();
            ops.pop_back();
            Part out;
            if (op == '&') {
                out.value = left.value & right.value;
                out.cost0 = min({left.cost0, right.cost0, left.cost0 + right.cost0 + 1});
                out.cost1 = min(left.cost1 + right.cost1, min(left.cost1, right.cost1) + 1);
            } else {
                out.value = left.value | right.value;
                out.cost0 = min(left.cost0 + right.cost0, min(left.cost0, right.cost0) + 1);
                out.cost1 = min({left.cost1, right.cost1, left.cost1 + right.cost1 + 1});
            }
            parts.push_back(out);
        };
        for (char ch : expression) {
            if (ch == '(') {
                ops.push_back(ch);
            } else if (ch == '0') {
                parts.push_back({0, 0, 1});
            } else if (ch == '1') {
                parts.push_back({1, 1, 0});
            } else if (ch == '&' || ch == '|') {
                while (!ops.empty() && (ops.back() == '&' || ops.back() == '|')) combine();
                ops.push_back(ch);
            } else {
                while (ops.back() != '(') combine();
                ops.pop_back();
            }
        }
        while (!ops.empty()) combine();
        Part whole = parts.back();
        return whole.value == 1 ? whole.cost0 : whole.cost1;
    }
};
