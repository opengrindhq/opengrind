#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ipsWithServerErrors(vector<string>& lines) {
        unordered_set<string> found;
        for (const string& line : lines) {
            string ip = line.substr(0, line.find(' '));
            size_t open = line.find('"');
            size_t close = line.find('"', open + 1);
            size_t status = line.find_first_not_of(' ', close + 1);
            if (line[status] == '5') found.insert(ip);
        }
        return vector<string>(found.begin(), found.end());
    }
};
