#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countConfusingNumbers(int n) {
        unordered_map<char, char> rotate = {{'0', '0'}, {'1', '1'}, {'6', '9'}, {'8', '8'}, {'9', '6'}};
        int count = 0;
        vector<long long> pending;
        for (long long x : {1, 6, 8, 9}) {
            if (x <= n) pending.push_back(x);
        }
        while (!pending.empty()) {
            long long x = pending.back();
            pending.pop_back();
            string text = to_string(x);
            string turnedText;
            for (int i = (int)text.size() - 1; i >= 0; i--) turnedText += rotate[text[i]];
            long long turned = stoll(turnedText);
            if (turned != x) count++;
            for (int d : {0, 1, 6, 8, 9}) {
                if (x * 10 + d <= n) pending.push_back(x * 10 + d);
            }
        }
        return count;
    }
};
