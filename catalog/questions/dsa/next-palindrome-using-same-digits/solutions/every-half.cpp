#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // rest is kept in rising order, so the halves come out from smallest to largest
    void build(const string& front, const string& rest, vector<string>& halves) {
        if (rest.empty()) {
            halves.push_back(front);
            return;
        }
        for (size_t k = 0; k < rest.size(); k++) {
            if (k > 0 && rest[k] == rest[k - 1]) continue;
            string others = rest;
            others.erase(k, 1);
            build(front + rest[k], others, halves);
        }
    }

public:
    string nextPalindrome(string s) {
        int n = s.size();
        int m = n / 2;
        string middle = (n % 2) ? s.substr(m, 1) : string();
        string digits = s.substr(0, m);
        sort(digits.begin(), digits.end());
        vector<string> halves;
        build("", digits, halves);
        for (const string& half : halves) {
            string made = half + middle + string(half.rbegin(), half.rend());
            if (made > s) return made;
        }
        return "";
    }
};
