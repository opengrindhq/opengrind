#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string simplifyPath(string path) {
        vector<string> names;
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
            vector<string> copy(names);
            if (part == "..") {
                if (!copy.empty()) {  // at the root there is no name to leave out
                    copy.pop_back();
                }
            } else {
                copy.push_back(part);
            }
            names = copy;
        }
        string result;
        for (const string& name : names) {
            result += "/" + name;
        }
        return result.empty() ? "/" : result;
    }
};
