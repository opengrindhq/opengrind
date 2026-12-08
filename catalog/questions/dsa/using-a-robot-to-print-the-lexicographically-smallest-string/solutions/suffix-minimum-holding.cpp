#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string robotWithString(string s) {
        int n = s.size();
        vector<char> suffixMin(n + 1, '{');  // '{' sorts after every lowercase letter
        for (int i = n - 1; i >= 0; i--) suffixMin[i] = min(s[i], suffixMin[i + 1]);
        vector<char> holding;
        string paper;
        for (int i = 0; i < n; i++) {
            holding.push_back(s[i]);
            while (!holding.empty() && holding.back() <= suffixMin[i + 1]) {
                paper += holding.back();
                holding.pop_back();
            }
        }
        return paper;
    }
};
