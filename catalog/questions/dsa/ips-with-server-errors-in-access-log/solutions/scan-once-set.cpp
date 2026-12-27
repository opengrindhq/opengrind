#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ipsWithServerErrors(vector<string>& lines) {
        unordered_set<string> found;
        for (const string& line : lines) {
            size_t open = line.find('"'), close = line.find('"', open + 1); // the only two quotes are around the request
            string before = line.substr(0, open), after = line.substr(close + 1);
            string ip = before.substr(0, before.find(' '));
            size_t start = after.find_first_not_of(' ');
            string status = after.substr(start, after.find(' ', start) - start);
            bool serverError = status[0] == '5';
            if (serverError) found.insert(ip);
        }
        return vector<string>(found.begin(), found.end());
    }
};
