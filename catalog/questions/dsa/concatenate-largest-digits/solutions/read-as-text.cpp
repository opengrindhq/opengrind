#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int concatenateLargestDigits(int a, int b, int c) {
        vector<string> texts = {to_string(a), to_string(b), to_string(c)};
        string answer = "";
        for (const string& text : texts) {
            int best = 0;
            for (int i = 1; i < (int)text.size(); i++) {
                if (text[i] > text[best]) best = i;
            }
            answer += text[best];
        }
        return stoi(answer);
    }
};
