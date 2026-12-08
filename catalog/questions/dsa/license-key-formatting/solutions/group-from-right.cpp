#include <algorithm>
#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string licenseKeyFormatting(string s, int k) {
        string key;
        for (char c : s) {
            if (c != '-') key += static_cast<char>(toupper(static_cast<unsigned char>(c)));
        }
        vector<string> groups;
        int end = key.size();
        while (end > 0) {
            int start = max(0, end - k);
            groups.push_back(key.substr(start, end - start));
            end -= k;
        }
        string result;
        for (int i = static_cast<int>(groups.size()) - 1; i >= 0; --i) {
            if (!result.empty()) result += '-';
            result += groups[i];
        }
        return result;
    }
};
