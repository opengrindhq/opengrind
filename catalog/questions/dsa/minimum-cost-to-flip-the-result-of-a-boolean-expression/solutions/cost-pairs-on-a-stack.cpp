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
            int value = op == '&' ? (left.value & right.value) : (left.value | right.value);
            // The operator can end up as & or as |. One of the two is a change.
            int andChange = op == '&' ? 0 : 1;
            int orChange = 1 - andChange;
            // An & is 0 with one side at 0, and 1 with both at 1. An | is the other way round.
            int and0 = min(left.cost0, right.cost0) + andChange;
            int and1 = left.cost1 + right.cost1 + andChange;
            int or0 = left.cost0 + right.cost0 + orChange;
            int or1 = min(left.cost1, right.cost1) + orChange;
            Part joined = {value, min(and0, or0), min(and1, or1)};
            parts.push_back(joined);
        };
        for (char ch : expression) {
            if (ch == '(') {
                ops.push_back(ch);
            } else if (ch == '0' || ch == '1') {
                // A 1 needs one change to be 0 and none to be 1. A 0 is the other way round.
                int digit = ch - '0';
                parts.push_back({digit, digit, 1 - digit});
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
