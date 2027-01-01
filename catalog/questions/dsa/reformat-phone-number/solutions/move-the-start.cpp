#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string reformatNumber(string number) {
        string digits;
        for (char ch : number) {
            if (ch >= '0' && ch <= '9') digits += ch;
        }
        vector<string> blocks;
        int start = 0;
        while (start < (int)digits.size()) {
            int left = (int)digits.size() - start;  // digits not yet in a block
            int size = min(3, left);
            if (left == 4) {
                size = 2;  // a block of three would leave one digit alone
            }
            string block = digits.substr(start, size);
            blocks.push_back(block);
            start += size;
        }
        string answer;
        for (size_t i = 0; i < blocks.size(); i++) {
            if (i > 0) answer += "-";
            answer += blocks[i];
        }
        return answer;
    }
};
