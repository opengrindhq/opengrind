#include <map>
#include <string>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
    string s1, s2;
    map<tuple<int, int, int>, bool> memo;

    static bool isDigit(char c) { return c >= '0' && c <= '9'; }

    // A run of digits can split into several numbers, so each prefix of the run is one reading.
    static vector<string> readings(const string& s, int i) {
        int end = i;
        while (end < (int)s.size() && isDigit(s[end])) end++;
        vector<string> out;
        for (int stop = i + 1; stop <= end; stop++) out.push_back(s.substr(i, stop - i));
        return out;
    }

    // gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
    // Only the string that is behind moves, so the one ahead waits for it.
    bool can(int i, int j, int gap) {
        int n1 = (int)s1.size(), n2 = (int)s2.size();
        if (i == n1 && j == n2) return gap == 0;
        auto state = make_tuple(i, j, gap);
        auto known = memo.find(state);
        if (known != memo.end()) return known->second;
        bool works = false;
        if (gap > 0) {
            if (j < n2) {
                if (isDigit(s2[j])) {
                    for (auto& piece : readings(s2, j))
                        if (can(i, j + (int)piece.size(), gap - stoi(piece))) { works = true; break; }
                } else {
                    works = can(i, j + 1, gap - 1);
                }
            }
        } else if (gap < 0) {
            if (i < n1) {
                if (isDigit(s1[i])) {
                    for (auto& piece : readings(s1, i))
                        if (can(i + (int)piece.size(), j, gap + stoi(piece))) { works = true; break; }
                } else {
                    works = can(i + 1, j, gap + 1);
                }
            }
        } else {
            // Both strings stand at the same place in the original.
            if (i < n1 && isDigit(s1[i])) {
                for (auto& piece : readings(s1, i))
                    if (can(i + (int)piece.size(), j, stoi(piece))) { works = true; break; }
            }
            if (!works && j < n2 && isDigit(s2[j])) {
                for (auto& piece : readings(s2, j))
                    if (can(i, j + (int)piece.size(), -stoi(piece))) { works = true; break; }
            }
            if (!works && i < n1 && j < n2 && !isDigit(s1[i]) && s1[i] == s2[j]) {
                works = can(i + 1, j + 1, 0);
            }
        }
        memo[state] = works;
        return works;
    }

public:
    bool possiblyEquals(string s1, string s2) {
        this->s1 = s1;
        this->s2 = s2;
        memo.clear();
        bool answer = can(0, 0, 0);
        return answer;
    }
};
