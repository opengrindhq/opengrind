#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string printLines(vector<string>& words) {
        string out;
        for (const string& word : words) {
            out += word;
            out += '\n';
        }
        return out;
    }
};
