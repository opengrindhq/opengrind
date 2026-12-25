#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftingLetters(string s, vector<int>& shifts) {
        string out = s;
        for (int i = 0; i < (int)s.size(); i++) {
            int shift = shifts[i];
            // The shift at index i moves every letter from 0 through i.
            for (int j = 0; j <= i; j++) {
                out[j] = 'a' + (out[j] - 'a' + shift) % 26;
            }
        }
        return out;
    }
};
