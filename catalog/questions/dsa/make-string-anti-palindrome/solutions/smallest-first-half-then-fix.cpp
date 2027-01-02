#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string makeAntiPalindrome(string s) {
        int n = s.size(), m = n / 2;
        vector<int> count(26, 0);
        for (char ch : s) count[ch - 'a']++;
        for (int c : count) if (c > m) return "-1";
        sort(s.begin(), s.end());
        string front = s.substr(0, m);
        vector<int> leftOver = count;  // letters still to place in the back
        vector<int> facing(26, 0);     // open pairs with this letter in front
        for (char ch : front) { leftOver[ch - 'a']--; facing[ch - 'a']++; }
        string back(m, 'a');           // back[p] faces front[p], so the back reads from p = m - 1 down
        for (int p = m - 1; p >= 0; p--) {
            int mirror = front[p] - 'a';
            // After this pair, p pairs are open. A letter that needs more than p of them has to go here.
            vector<int> mustGo;
            for (int c = 0; c < 26; c++) if (leftOver[c] + facing[c] > p) mustGo.push_back(c);
            for (int letter = 0; letter < 26; letter++) {
                if (leftOver[letter] == 0 || letter == mirror) continue;
                bool ok = true;
                for (int c : mustGo) if (c != letter && c != mirror) ok = false;
                if (ok) {
                    back[p] = char('a' + letter);
                    leftOver[letter]--;
                    facing[mirror]--;
                    break;
                }
            }
        }
        reverse(back.begin(), back.end());
        return front + back;
    }
};
