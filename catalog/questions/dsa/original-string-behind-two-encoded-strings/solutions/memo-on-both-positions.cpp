#include <map>
#include <string>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    string s1, s2;
    map<tuple<int, int, int>, bool> memo;

    static bool isDigit(char c) { return c >= '0' && c <= '9'; }

    // Each prefix of a run of digits is one number: (characters used, value).
    static vector<pair<int, int>> readings(const string& s, int i) {
        int end = i;
        while (end < (int)s.size() && isDigit(s[end])) end++;
        vector<pair<int, int>> out;
        for (int t = 1; t <= end - i; t++) out.push_back({t, stoi(s.substr(i, t))});
        return out;
    }

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    bool can(int i, int j, int gap) {
        int n1 = (int)s1.size(), n2 = (int)s2.size();
        if (i == n1 && j == n2) return gap == 0;
        auto key = make_tuple(i, j, gap);
        auto it = memo.find(key);
        if (it != memo.end()) return it->second;
        bool result = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2[j])) {
                    for (auto& r : readings(s2, j))
                        if (can(i, j + r.first, gap - r.second)) { result = true; break; }
                } else {
                    result = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1[i])) {
                    for (auto& r : readings(s1, i))
                        if (can(i + r.first, j, gap + r.second)) { result = true; break; }
                } else {
                    result = can(i + 1, j, gap + 1);
                }
            }
        } else {
            if (i < n1 && isDigit(s1[i])) {
                for (auto& r : readings(s1, i))
                    if (can(i + r.first, j, r.second)) { result = true; break; }
            }
            if (!result && j < n2 && isDigit(s2[j])) {
                for (auto& r : readings(s2, j))
                    if (can(i, j + r.first, -r.second)) { result = true; break; }
            }
            if (!result && i < n1 && j < n2 && !isDigit(s1[i]) && s1[i] == s2[j]) {
                result = can(i + 1, j + 1, 0);
            }
        }
        memo[key] = result;
        return result;
    }

public:
    bool possiblyEquals(string s1, string s2) {
        this->s1 = s1;
        this->s2 = s2;
        memo.clear();
        return can(0, 0, 0);
    }
};
