#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<string> splitTop(const string& body) {
        vector<string> parts;
        int depth = 0, start = 0;
        for (int i = 0; i < (int)body.size(); i++) {
            char ch = body[i];
            if (ch == '[') {
                depth++;
            } else if (ch == ']') {
                depth--;
            } else if (ch == ',' && depth == 0) {
                parts.push_back(body.substr(start, i - start));
                start = i + 1;
            }
        }
        parts.push_back(body.substr(start));
        return parts;
    }

public:
    NestedInteger deserialize(string s) {
        if (s[0] != '[') return NestedInteger(stoi(s));
        NestedInteger result;
        string body = s.substr(1, s.size() - 2);
        if (!body.empty()) {
            for (const string& part : splitTop(body)) result.add(deserialize(part));
        }
        return result;
    }
};
