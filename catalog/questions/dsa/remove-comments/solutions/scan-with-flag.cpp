#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> removeComments(vector<string>& source) {
        vector<string> answer;
        string current;  // the line being built; it can carry on past a source line break inside a block comment
        bool inBlock = false;
        for (const string& line : source) {
            size_t i = 0;
            while (i < line.size()) {
                bool hasPair = i + 1 < line.size();
                if (inBlock) {
                    if (hasPair && line[i] == '*' && line[i + 1] == '/') {
                        inBlock = false;
                        i += 2;
                    } else {
                        i++;
                    }
                } else if (hasPair && line[i] == '/' && line[i + 1] == '/') {
                    break;
                } else if (hasPair && line[i] == '/' && line[i + 1] == '*') {
                    inBlock = true;
                    i += 2;
                } else {
                    current += line[i];
                    i++;
                }
            }
            if (!inBlock && !current.empty()) {
                answer.push_back(current);
                current.clear();
            }
        }
        return answer;
    }
};
