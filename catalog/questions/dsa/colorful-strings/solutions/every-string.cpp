#include <string>
using namespace std;

class Solution {
public:
    long long countStrings(int n, int r, int b, int g) {
        const string letters = "RBG";
        long long endings = 1; // ways to fill the places after the first
        for (int i = 1; i < n; i++) {
            endings *= 3;
        }
        long long total = 0;
        for (int first = 0; first < 3; first++) {
            long long kept = 0; // strings with this first letter that have enough of every letter
            for (long long code = 0; code < endings; code++) {
                string s(1, letters[first]);
                long long rest = code; // each base-3 digit picks one letter
                for (int i = 1; i < n; i++) {
                    s += letters[rest % 3];
                    rest /= 3;
                }
                int red = 0, blue = 0, green = 0;
                for (char letter : s) {
                    if (letter == 'R') red++;
                    else if (letter == 'B') blue++;
                    else green++;
                }
                if (red >= r && blue >= b && green >= g) {
                    kept++;
                }
            }
            total += kept;
        }
        return total;
    }
};
