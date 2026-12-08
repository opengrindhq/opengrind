#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestTimeFromDigits(vector<int>& arr) {
        string best = "";
        for (int a = 0; a < 4; a++) {
            for (int b = 0; b < 4; b++) {
                for (int c = 0; c < 4; c++) {
                    for (int d = 0; d < 4; d++) {
                        if (a == b || a == c || a == d || b == c || b == d || c == d) continue;
                        int hour = 10 * arr[a] + arr[b];
                        int minute = 10 * arr[c] + arr[d];
                        if (hour < 24 && minute < 60) {
                            string text = {char('0' + hour / 10), char('0' + hour % 10), ':',
                                           char('0' + minute / 10), char('0' + minute % 10)};
                            if (text > best) best = text;
                        }
                    }
                }
            }
        }
        return best;
    }
};
