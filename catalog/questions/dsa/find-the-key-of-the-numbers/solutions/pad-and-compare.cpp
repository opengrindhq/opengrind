#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int generateKey(int num1, int num2, int num3) {
        vector<string> padded;
        for (int num : {num1, num2, num3}) {
            string text = to_string(num);
            while (text.size() < 4) text = "0" + text;
            padded.push_back(text);
        }
        string key = "";
        for (int column = 0; column < 4; column++) {
            char smallest = min({padded[0][column], padded[1][column], padded[2][column]});
            key += smallest;
        }
        // Reading the text as an integer drops the zeros at its front.
        return stoi(key);
    }
};
