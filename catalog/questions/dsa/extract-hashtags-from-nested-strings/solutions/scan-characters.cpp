#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> extractHashtagStrings(vector<vector<string>>& rows) {
        vector<string> result;
        for (const auto& row : rows) {
            for (const auto& s : row) {
                for (size_t i = 0; i < s.size(); i++) {
                    if (s[i] != '#') continue;
                    // Past either end of the string counts as a space.
                    char before = i > 0 ? s[i - 1] : ' ';
                    char after = i + 1 < s.size() ? s[i + 1] : ' ';
                    bool isTag = before == ' ' && isalnum((unsigned char)after);
                    if (isTag) {
                        result.push_back(s);
                        break;
                    }
                }
            }
        }
        return result;
    }
};
