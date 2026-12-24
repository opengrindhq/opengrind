#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string addSpaces(string s, vector<int>& spaces) {
        string result = s;
        for (int offset = 0; offset < (int)spaces.size(); offset++) {
            int position = spaces[offset];
            // Each earlier space made the string one longer, so the position moves right by that many.
            int at = position + offset;
            result = result.substr(0, at) + " " + result.substr(at);
        }
        return result;
    }
};
