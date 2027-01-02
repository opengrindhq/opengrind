#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    string finalDirection(string moves) {
        unordered_map<char, char> rightOf = {{'N', 'E'}, {'E', 'S'}, {'S', 'W'}, {'W', 'N'}};
        unordered_map<char, char> leftOf = {{'N', 'W'}, {'W', 'S'}, {'S', 'E'}, {'E', 'N'}};
        char heading = 'N';
        for (char turn : moves) {
            if (turn == 'R') {
                heading = rightOf[heading];
            } else {
                heading = leftOf[heading];
            }
        }
        return string(1, heading);
    }
};
