#include <string>
using namespace std;

class Solution {
public:
    string finalDirection(string moves) {
        string names = "NESW";
        int net = 0;
        for (char turn : moves) {
            if (turn == 'R') {
                net += 1;
            } else {
                net -= 1;
            }
        }
        // % keeps the sign of net here, so add 4 before the last %.
        int place = ((net % 4) + 4) % 4;
        return string(1, names[place]);
    }
};
