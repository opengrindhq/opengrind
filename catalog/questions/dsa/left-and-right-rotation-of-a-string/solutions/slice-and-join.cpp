#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> rotateString(string text, int d) {
        int n = text.size();
        // A full turn of n moves changes nothing, so only the moves left over count.
        int k = d % n;
        // The last k letters start at n - k, so the right rotation cuts there.
        return {text.substr(k) + text.substr(0, k), text.substr(n - k) + text.substr(0, n - k)};
    }
};
