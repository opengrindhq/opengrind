#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int countConfusingNumbers(int n) {
        unordered_map<char, char> rotate = {{'0', '0'}, {'1', '1'}, {'6', '9'}, {'8', '8'}, {'9', '6'}};
        int count = 0;
        for (int x = 1; x <= n; x++) {
            string text = to_string(x);
            bool canTurn = true;
            for (char c : text) {
                if (!rotate.count(c)) canTurn = false;
            }
            if (canTurn) {
                string turnedText;
                for (int i = (int)text.size() - 1; i >= 0; i--) turnedText += rotate[text[i]];
                long long turned = stoll(turnedText);
                if (turned != x) count++;
            }
        }
        return count;
    }
};
