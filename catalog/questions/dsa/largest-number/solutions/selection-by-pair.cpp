#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestNumber(vector<int>& nums) {
        vector<string> parts;
        for (int n : nums) parts.push_back(to_string(n));
        string joined;
        while (!parts.empty()) {
            int best = 0;
            for (int i = 1; i < (int)parts.size(); i++) {
                const string &a = parts[i], &b = parts[best];
                string ab = a + b, ba = b + a;  // same length, so the bigger text is the bigger number
                if (ab > ba) best = i;
            }
            joined += parts[best];
            parts.erase(parts.begin() + best);
        }
        return joined[0] == '0' ? string("0") : joined;
    }
};
