#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isValid(string code) {
        vector<string> stack;
        bool closed = false;
        size_t i = 0, n = code.size();
        while (i < n) {
            if (stack.empty() && (closed || code[i] != '<')) return false;
            if (code[i] != '<') {
                i++;
                continue;
            }
            if (code.compare(i, 9, "<![CDATA[") == 0) {
                if (stack.empty()) return false;
                size_t end = code.find("]]>", i + 9);
                if (end == string::npos) return false;
                i = end + 3;
            } else if (code.compare(i, 2, "</") == 0) {
                size_t end = code.find('>', i);
                if (end == string::npos || stack.empty() || stack.back() != code.substr(i + 2, end - i - 2)) return false;
                stack.pop_back();
                if (stack.empty()) closed = true;
                i = end + 1;
            } else {
                size_t end = code.find('>', i);
                if (end == string::npos) return false;
                string name = code.substr(i + 1, end - i - 1);
                if (!validName(name)) return false;
                stack.push_back(name);
                i = end + 1;
            }
        }
        return closed && stack.empty();
    }

private:
    static bool validName(const string& name) {
        if (name.empty() || name.size() > 9) return false;
        for (char ch : name) {
            if (ch < 'A' || ch > 'Z') return false;
        }
        return true;
    }
};
