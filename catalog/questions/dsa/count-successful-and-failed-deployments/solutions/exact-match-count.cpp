#include <regex>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countDeployments(vector<string>& entries) {
        static const regex record(R"re([ \t\r\n]*\{[ \t\r\n]*"status"[ \t\r\n]*:[ \t\r\n]*"(success|failed)"[ \t\r\n]*\}[ \t\r\n]*)re");
        vector<int> counts(3, 0);
        smatch match;
        for (const string& entry : entries) {
            if (!regex_match(entry, match, record)) {
                counts[2]++;
            } else if (match[1].str() == "success") {
                counts[0]++;
            } else {
                counts[1]++;
            }
        }
        return counts;
    }
};
