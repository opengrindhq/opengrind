#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestNumber(vector<int>& nums) {
        vector<string> parts;
        for (int n : nums) parts.push_back(to_string(n));
        sort(parts.begin(), parts.end(), [](const string& a, const string& b) {
            string ab = a + b, ba = b + a;
            return ab > ba;
        });
        string joined;
        for (const string& p : parts) joined += p;
        return joined[0] == '0' ? string("0") : joined;
    }
};
