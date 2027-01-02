#include <string>
#include <vector>
using namespace std;

class Solution {
    static string skipBlanks(const string& text) {
        size_t start = text.find_first_not_of(" \t\r\n");
        return start == string::npos ? "" : text.substr(start);
    }

public:
    vector<int> countDeployments(vector<string>& entries) {
        const vector<vector<string>> SHAPE = {{"{"}, {"\"status\""}, {":"}, {"\"success\"", "\"failed\""}, {"}"}};
        vector<int> counts(3, 0);
        for (const string& entry : entries) {
            string rest = entry;
            string word = "";
            size_t read = 0;
            for (const vector<string>& options : SHAPE) {
                rest = skipBlanks(rest);
                string piece = "";
                for (const string& option : options) {
                    if (rest.compare(0, option.size(), option) == 0) {
                        piece = option;
                    }
                }
                if (piece.empty()) {
                    break;
                }
                rest = rest.substr(piece.size());
                read++;
                if (options.size() > 1) {
                    word = piece;
                }
            }
            if (read < SHAPE.size() || !skipBlanks(rest).empty()) {
                counts[2]++;
            } else if (word == "\"success\"") {
                counts[0]++;
            } else {
                counts[1]++;
            }
        }
        return counts;
    }
};
