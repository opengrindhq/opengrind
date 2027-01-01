#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string convertDateToBinary(string date) {
        vector<string> parts = {date.substr(0, 4), date.substr(5, 2), date.substr(8, 2)};
        string answer;
        for (const string& part : parts) {
            int rest = stoi(part);
            string digits;  // the last digit comes first
            while (rest > 0) {
                int bit = rest % 2;  // 1 when one is left over after making pairs
                digits += char('0' + bit);
                rest /= 2;  // the pairs, to be paired in their turn
            }
            reverse(digits.begin(), digits.end());
            if (!answer.empty()) {
                answer += '-';
            }
            answer += digits;
        }
        return answer;
    }
};
