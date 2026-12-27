#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countErrors(vector<string>& lines) {
        map<string, int> counts; // keeps its keys in message order
        for (const string& line : lines) {
            string rest = line.substr(line.find(' ') + 1);
            size_t sep = rest.find(": ");
            string level = rest.substr(0, sep);
            string message = rest.substr(sep + 2);
            if (level == "ERROR") {
                counts[message]++;
            }
        }
        vector<string> result;
        for (const auto& [key, count] : counts) {
            result.push_back(to_string(count) + " " + key);
        }
        return result;
    }
};
