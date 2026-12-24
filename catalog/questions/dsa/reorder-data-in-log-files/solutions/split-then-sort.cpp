#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reorderLogFiles(vector<string>& logs) {
        vector<string> wordLogs, numberLogs;
        for (const string& log : logs) {
            string text = log.substr(log.find(' ') + 1);  // everything after the identifier
            char first = text[0];
            if (first >= '0' && first <= '9') numberLogs.push_back(log);
            else wordLogs.push_back(log);
        }
        // The text decides, the identifier breaks ties.
        auto key = [](const string& log) {
            size_t space = log.find(' ');
            string identifier = log.substr(0, space), text = log.substr(space + 1);
            return make_pair(text, identifier);
        };
        vector<string> ordered = wordLogs;
        sort(ordered.begin(), ordered.end(), [&](const string& a, const string& b) { return key(a) < key(b); });
        // The number lines were never sorted.
        vector<string> joined = ordered;
        joined.insert(joined.end(), numberLogs.begin(), numberLogs.end());
        return joined;
    }
};
