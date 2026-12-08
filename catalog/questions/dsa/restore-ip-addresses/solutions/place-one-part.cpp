#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> restoreIpAddresses(string s) {
        vector<string> answers;
        vector<string> parts;
        place(s, 0, parts, answers);
        return answers;
    }

private:
    static bool isValid(const string& part) {
        return part == "0" || (part[0] != '0' && stoi(part) <= 255);
    }

    void place(const string& s, size_t start, vector<string>& parts, vector<string>& answers) {
        if (parts.size() == 4) {
            if (start == s.size()) {
                string address = parts[0];
                for (size_t i = 1; i < parts.size(); i++) address += "." + parts[i];
                answers.push_back(address);
            }
            return;
        }
        for (size_t length = 1; length <= 3 && start + length <= s.size(); length++) {
            string part = s.substr(start, length);
            if (!isValid(part)) continue;
            parts.push_back(part);
            place(s, start + length, parts, answers);
            parts.pop_back();
        }
    }
};
