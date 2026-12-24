#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string findReplaceString(string s, vector<int>& indices, vector<string>& sources, vector<string>& targets) {
        // Start position -> (length of the source, target), only for edits whose source really is there in s.
        // A map hands them back in order of start position.
        map<int, pair<int, string>> edits;
        for (size_t j = 0; j < indices.size(); j++) {
            bool matched = s.compare(indices[j], sources[j].size(), sources[j]) == 0;
            if (matched) {
                edits[indices[j]] = {(int)sources[j].size(), targets[j]};
            }
        }
        string pieces;
        int pos = 0;  // everything in s before pos is already dealt with
        for (const auto& edit : edits) {
            int start = edit.first;
            int length = edit.second.first;
            const string& newText = edit.second.second;
            int end = start + length;
            string untouched = s.substr(pos, start - pos);
            pieces += untouched;
            pos = end;  // past the source
            pieces += newText;
        }
        string untouched = s.substr(pos);
        pieces += untouched;
        return pieces;
    }
};
