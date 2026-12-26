#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string tenthLine(string text) {
        vector<string> lines(1);
        for (char c : text) {
            if (c == '\n') lines.push_back("");
            else lines.back() += c;
        }
        return lines.size() > 9 ? lines[9] : "";
    }
};
