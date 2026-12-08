#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> duplicateCharacters(string s) {
        int count[256] = {0};
        vector<char> order;
        for (char c : s) {
            if (count[(unsigned char)c]++ == 0) order.push_back(c);
        }
        vector<string> result;
        for (char c : order) {
            int n = count[(unsigned char)c];
            if (n > 1) result.push_back(string(1, c) + " " + to_string(n));
        }
        return result;
    }
};
