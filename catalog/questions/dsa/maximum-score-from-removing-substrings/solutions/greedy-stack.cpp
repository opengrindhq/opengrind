#include <string>
using namespace std;

class Solution {
public:
    int maximumGain(string s, int x, int y) {
        string rest;
        if (x >= y) {
            int gained = strip(s, 'a', 'b', x, rest);
            string unused;
            return gained + strip(rest, 'b', 'a', y, unused);
        }
        int gained = strip(s, 'b', 'a', y, rest);
        string unused;
        return gained + strip(rest, 'a', 'b', x, unused);
    }

private:
    // Removes each `first` followed by `second` as it is found, left to right; what is left goes into kept.
    int strip(const string& chars, char first, char second, int gain, string& kept) {
        int points = 0;
        for (char ch : chars) {
            if (ch == second && !kept.empty() && kept.back() == first) {
                kept.pop_back();
                points += gain;
            } else {
                kept.push_back(ch);
            }
        }
        return points;
    }
};
