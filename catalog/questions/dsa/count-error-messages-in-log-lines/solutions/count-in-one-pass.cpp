#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countErrors(vector<string>& lines) {
        map<string, int> counts;
        for (const string& line : lines) {
            string rest = line.substr(line.find(' ') + 1);
            size_t sep = rest.find(": ");
            if (rest.substr(0, sep) == "ERROR") {
                counts[rest.substr(sep + 2)]++;
            }
        }
        vector<string> result;
        for (const auto& entry : counts) {
            result.push_back(to_string(entry.second) + " " + entry.first);
        }
        return result;
    }
};
