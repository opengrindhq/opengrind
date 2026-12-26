#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string multisetCheck(string a, string b, string c) {
        string all = a + b;
        sort(all.begin(), all.end());
        sort(c.begin(), c.end());
        return all == c ? "YES" : "NO";
    }
};
