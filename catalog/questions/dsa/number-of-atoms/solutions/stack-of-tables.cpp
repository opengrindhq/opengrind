#include <cctype>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string countOfAtoms(string formula) {
        vector<map<string, long long>> frames(1);
        size_t i = 0, n = formula.size();
        while (i < n) {
            char ch = formula[i];
            if (ch == '(') {
                frames.emplace_back();
                i++;
            } else if (ch == ')') {
                i++;
                size_t start = i;
                while (i < n && isdigit(static_cast<unsigned char>(formula[i]))) i++;
                long long times = (start == i) ? 1 : stoll(formula.substr(start, i - start));
                map<string, long long> group = frames.back();
                frames.pop_back();
                for (const auto& entry : group) {
                    frames.back()[entry.first] += entry.second * times;
                }
            } else {
                size_t start = i++;
                while (i < n && islower(static_cast<unsigned char>(formula[i]))) i++;
                string name = formula.substr(start, i - start);
                size_t countStart = i;
                while (i < n && isdigit(static_cast<unsigned char>(formula[i]))) i++;
                long long count = (countStart == i) ? 1 : stoll(formula.substr(countStart, i - countStart));
                frames.back()[name] += count;
            }
        }
        string out;
        for (const auto& entry : frames.back()) {
            out += entry.first;
            if (entry.second > 1) out += to_string(entry.second);
        }
        return out;
    }
};
