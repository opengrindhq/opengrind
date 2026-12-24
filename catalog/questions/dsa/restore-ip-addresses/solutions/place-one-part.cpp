#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> restoreIpAddresses(string s) {
        vector<string> answers;
        vector<string> parts;  // the parts taken so far, shared by every call
        place(s, 0, parts, answers);
        return answers;
    }

private:
    void place(const string& s, int start, vector<string>& parts, vector<string>& answers) {
        if (parts.size() == 4) {
            if (start == (int)s.size()) {
                string address = parts[0] + "." + parts[1] + "." + parts[2] + "." + parts[3];
                answers.push_back(address);
            }
            return;
        }
        for (int length = 1; length <= 3; length++) {
            int end = start + length;
            if (end > (int)s.size()) break;
            string part = s.substr(start, length);
            int value = stoi(part);
            bool leadingZero = length > 1 && part[0] == '0';
            bool allowed = value <= 255 && !leadingZero;
            if (!allowed) continue;
            parts.push_back(part);
            place(s, end, parts, answers);
            parts.pop_back();
        }
    }
};
