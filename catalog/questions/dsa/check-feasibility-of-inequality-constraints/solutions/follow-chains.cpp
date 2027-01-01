#include <map>
#include <set>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // An arrow means target < source + gap, or <= when the sign is "<=".
    // '0' stands for the number zero, so a constant is a gap from it.
    struct Arrow {
        char source, target;
        int gap;
        string sign;
    };

    map<char, vector<Arrow>> out;
    set<char> onChain;
    char start = '0';

    bool clash(char node, int total, bool strict) {
        // The chain so far says node < start + total, or <= when no step was strict.
        bool back = onChain.count(node) > 0;
        if (back) {
            return node == start && (total < 0 || (total == 0 && strict));
        }
        onChain.insert(node);
        auto found = out.find(node);
        if (found != out.end()) {
            for (const Arrow& arrow : found->second) {
                if (clash(arrow.target, total + arrow.gap, strict || arrow.sign == "<")) return true;
            }
        }
        onChain.erase(node);
        return false;
    }

public:
    bool checkConstraints(vector<string>& constraints) {
        vector<Arrow> arrows;
        for (const string& text : constraints) {
            istringstream in(text);
            string left, op, right;
            in >> left >> op >> right;
            char other = '0';
            int k = 0;
            if (right[0] >= 'a' && right[0] <= 'z') other = right[0];
            else k = stoi(right);
            if (op[0] == '<') {
                arrows.push_back({other, left[0], k, op});
            } else {
                op[0] = '<';
                arrows.push_back({left[0], other, -k, op});
            }
        }
        for (const Arrow& arrow : arrows) out[arrow.source].push_back(arrow);
        for (const auto& entry : out) {
            start = entry.first;
            if (clash(start, 0, false)) return false;
        }
        return true;
    }
};
