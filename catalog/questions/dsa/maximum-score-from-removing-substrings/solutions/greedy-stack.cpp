#include <string>
using namespace std;

class Solution {
public:
    int maximumGain(string s, int x, int y) {
        // Strip the pair worth more first. Then strip the other pair from what is left.
        string rest, unused;
        int gained, more;
        if (x >= y) {
            gained = strip(s, 'a', 'b', x, rest);
            more = strip(rest, 'b', 'a', y, unused);
        } else {
            gained = strip(s, 'b', 'a', y, rest);
            more = strip(rest, 'a', 'b', x, unused);
        }
        return gained + more;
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
