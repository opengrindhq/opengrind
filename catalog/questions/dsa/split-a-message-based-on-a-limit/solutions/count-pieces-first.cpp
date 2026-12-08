#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> splitMessage(string message, int limit) {
        int total = message.size();
        int digitSum = 0;  // digits in the piece numbers 1 to k - 1
        for (int k = 1; k <= total; k++) {
            if (k > 1) digitSum += to_string(k - 1).size();
            int widthK = to_string(k).size();
            if (k > 1 && limit - 3 - widthK - (int)to_string(k - 1).size() < 1) continue;
            int fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
            int lastLetters = total - fullLetters;
            if (lastLetters >= 1 && lastLetters <= limit - 3 - 2 * widthK) {
                vector<string> pieces;
                int start = 0;
                for (int i = 1; i < k; i++) {
                    int size = limit - 3 - widthK - (int)to_string(i).size();
                    pieces.push_back(message.substr(start, size) + "<" + to_string(i) + "/" + to_string(k) + ">");
                    start += size;
                }
                pieces.push_back(message.substr(start) + "<" + to_string(k) + "/" + to_string(k) + ">");
                return pieces;
            }
        }
        return {};
    }
};
