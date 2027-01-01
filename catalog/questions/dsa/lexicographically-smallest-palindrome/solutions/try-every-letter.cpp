#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string makeSmallestPalindrome(string s) {
        string letters = "abcdefghijklmnopqrstuvwxyz";
        int n = (int)s.size();
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            char left = s[i], right = s[j];
            vector<int> costs;
            for (char letter : letters) {
                costs.push_back((letter != left ? 1 : 0) + (letter != right ? 1 : 0));
            }
            // min_element returns the first of the lowest costs, so ties go to the earlier letter.
            int pick = (int)(min_element(costs.begin(), costs.end()) - costs.begin());
            s[i] = letters[pick];
            s[j] = letters[pick];
        }
        return s;
    }
};
