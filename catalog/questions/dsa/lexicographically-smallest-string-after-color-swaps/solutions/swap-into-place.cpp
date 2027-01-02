#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string smallestAfterColorSwaps(string s, string colors) {
        string letters = s, colour;
        for (char c : s) colour += colors[c - 'a'];
        int n = letters.size();
        for (int place = 0; place < n; place++) {
            // The first letter after this place with a different colour.
            int other = place + 1;
            while (other < n && colour[other] == colour[place]) other++;
            int pick = place;
            if (other < n && letters[other] < letters[place]) pick = other;
            // Every letter it passes has the other colour, so each swap is allowed.
            for (int at = pick; at > place; at--) {
                swap(letters[at - 1], letters[at]);
                swap(colour[at - 1], colour[at]);
            }
        }
        return letters;
    }
};
