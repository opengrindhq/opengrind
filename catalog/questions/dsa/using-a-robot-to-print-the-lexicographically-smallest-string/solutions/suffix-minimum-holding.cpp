#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<char> smallestFromEach(const string& s) {
        int n = s.size();
        vector<char> smallest(n + 1, '{');  // '{' sorts after every lowercase letter
        for (int j = n - 1; j >= 0; j--) {
            char later = smallest[j + 1];
            smallest[j] = min(s[j], later);
        }
        return smallest;
    }

public:
    string robotWithString(string s) {
        int n = s.size();
        vector<char> suffixMin = smallestFromEach(s);
        vector<char> holding;
        string paper;
        for (int i = 0; i < n; i++) {
            char letter = s[i];
            char smallestLeft = suffixMin[i + 1];  // the smallest letter still to come
            holding.push_back(letter);
            while (!holding.empty() && holding.back() <= smallestLeft) {
                paper += holding.back();
                holding.pop_back();
            }
        }
        return paper;
    }
};
