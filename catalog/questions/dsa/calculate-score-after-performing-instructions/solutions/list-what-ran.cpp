#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int calculateScore(vector<string>& instructions, vector<int>& values) {
        int n = instructions.size();
        vector<int> ran;
        int score = 0;
        int i = 0;
        while (i >= 0 && i < n) {
            int looks = 0;
            bool repeat = false;
            for (int old : ran) {
                looks++;
                if (old == i) {
                    repeat = true;
                    break;
                }
            }
            if (repeat) break;
            ran.push_back(i);
            const string& action = instructions[i];
            int value = values[i];
            if (action == "add") {
                score += value;
                i++;
            } else {
                i += value;
            }
        }
        return score;
    }
};
