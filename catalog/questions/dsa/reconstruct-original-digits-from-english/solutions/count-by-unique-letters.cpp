#include <string>
#include <vector>
using namespace std;

class Solution {
    // The letter that settles each digit, from zero to nine.
    const string LETTER = "zowhufxsgi";
    // The other digits whose words use that same letter.
    const vector<vector<int>> OTHERS = {{}, {0, 2, 4}, {}, {8}, {}, {4}, {}, {6}, {}, {5, 6, 8}};
    // Every digit comes after its OTHERS, so their counts are known when it needs them.
    const vector<int> ORDER = {0, 2, 4, 6, 8, 1, 3, 5, 7, 9};

public:
    string originalDigits(string s) {
        vector<int> letters(26, 0);
        for (char ch : s) letters[ch - 'a']++;
        vector<int> count(10, 0);
        for (int digit : ORDER) {
            char letter = LETTER[digit];
            const vector<int>& others = OTHERS[digit];
            int total = letters[letter - 'a'];
            int taken = 0;  // how many of this letter the other words use
            for (int other : others) taken += count[other];
            count[digit] = total - taken;
        }
        string out;
        for (int digit = 0; digit < 10; digit++) out += string(count[digit], char('0' + digit));
        return out;
    }
};
