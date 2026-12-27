#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isValid(string code) {
        vector<string> stack;  // names of the tags still open, newest last
        bool closed = false;  // has the outer tag pair ended?
        size_t i = 0, n = code.size();
        while (i < n) {
            size_t end = i;  // the last character of the piece that starts at i
            if (stack.empty() && (closed || code[i] != '<')) return false;
            if (code[i] != '<') {
                i++;
                continue;
            }
            if (code.compare(i, 9, "<![CDATA[") == 0) {
                if (stack.empty()) return false;
                size_t marker = code.find("]]>", i + 9);
                if (marker == string::npos) return false;
                end = marker + 2;  // everything up to the first ]]> is plain text
                i = end + 1;
            } else if (code.compare(i, 2, "</") == 0) {
                end = code.find('>', i);
                if (end == string::npos || stack.empty()) return false;
                string name = code.substr(i + 2, end - i - 2);
                if (name != stack.back()) return false;  // only the newest open tag may close
                stack.pop_back();
                if (stack.empty()) closed = true;
                i = end + 1;
            } else {
                end = code.find('>', i);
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
