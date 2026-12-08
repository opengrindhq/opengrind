#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> charCounts(string s) {
        map<char, int> counts;
        for (char c : s) {
            if (c != ' ') counts[c]++;
        }
        vector<string> out;
        for (const auto& [c, n] : counts) out.push_back(string(1, c) + " " + to_string(n));
        return out;
    }
};
