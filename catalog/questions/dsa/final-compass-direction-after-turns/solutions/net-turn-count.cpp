#include <string>
using namespace std;

class Solution {
public:
    string finalDirection(string moves) {
        string names = "NESW";
        int d = 0;
        for (char c : moves) {
            if (c == 'R') d++;
            else d--;
        }
        return string(1, names[((d % 4) + 4) % 4]);
    }
};
