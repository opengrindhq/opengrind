#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string findReplaceString(string s, vector<int>& indices, vector<string>& sources, vector<string>& targets) {
        // Start index -> (length of the source, target), only for edits whose source really is there.
        map<int, pair<int, string>> edits;
        for (size_t j = 0; j < indices.size(); j++) {
            int i = indices[j];
            if (s.compare(i, sources[j].size(), sources[j]) == 0) {
                edits[i] = {(int)sources[j].size(), targets[j]};
            }
        }
        string out;
        int pos = 0;
        for (const auto& edit : edits) {
            int i = edit.first;
            out += s.substr(pos, i - pos);
            out += edit.second.second;
            pos = i + edit.second.first;
        }
        out += s.substr(pos);
        return out;
    }
};
