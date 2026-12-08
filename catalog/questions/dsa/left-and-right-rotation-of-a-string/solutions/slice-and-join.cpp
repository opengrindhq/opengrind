#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> rotateString(string text, int d) {
        int n = text.size();
        int k = d % n;
        return {text.substr(k) + text.substr(0, k), text.substr(n - k) + text.substr(0, n - k)};
    }
};
