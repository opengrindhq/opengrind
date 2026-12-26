#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> duplicateCharacters(string s) {
        int counts[256] = {0};
        // The characters in the order they first appear.
        vector<char> order;
        for (char ch : s) {
            if (counts[(unsigned char)ch]++ == 0) order.push_back(ch);
        }
        vector<string> result;
        for (char ch : order) {
            int n = counts[(unsigned char)ch];
            if (n > 1) result.push_back(string(1, ch) + " " + to_string(n));
        }
        return result;
    }
};
