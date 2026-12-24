#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string simplifyPath(string path) {
        vector<string> stack;  // the names kept so far, the newest last
        vector<string> parts;
        stringstream reader(path);
        string piece;
        while (getline(reader, piece, '/')) {
            parts.push_back(piece);
        }
        for (const string& part : parts) {
            if (part.empty() || part == ".") {
                continue;
            }
            if (part == "..") {
                if (!stack.empty()) {  // an empty stack is the root, and nothing is above it
                    stack.pop_back();
                }
            } else {
                stack.push_back(part);
            }
        }
        string result;
        for (const string& name : stack) {
            result += "/" + name;
        }
        return result.empty() ? "/" : result;
    }
};
