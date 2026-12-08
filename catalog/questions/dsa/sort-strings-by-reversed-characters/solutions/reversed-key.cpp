#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> sortByReversedCharacters(vector<string>& strings) {
        sort(strings.begin(), strings.end(), [](const string& a, const string& b) {
            return string(a.rbegin(), a.rend()) < string(b.rbegin(), b.rend());
        });
        return strings;
    }
};
