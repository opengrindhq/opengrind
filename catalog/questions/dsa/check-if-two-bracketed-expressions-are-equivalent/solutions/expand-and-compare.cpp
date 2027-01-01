#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkEquivalent(string s1, string s2) {
        return counts(s1) == counts(s2);
    }

private:
    map<char, int> counts(const string& expr) {
        map<char, int> totals;
        vector<int> groups{1};
        int pending = 1;
        for (char ch : expr) {
            if (ch == '+') continue;
            if (ch == '-') {
                pending = -pending;
            } else if (ch == '(') {
                groups.push_back(groups.back() * pending);
                pending = 1;
            } else if (ch == ')') {
                groups.pop_back();
                pending = 1;
            } else {
                int sign = groups.back() * pending;
                totals[ch] += sign;
                pending = 1;
            }
        }
        for (auto it = totals.begin(); it != totals.end();) {
            if (it->second == 0) it = totals.erase(it);
            else ++it;
        }
        return totals;
    }
};
