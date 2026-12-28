#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    vector<int> executeInstructions(int n, vector<int>& startPos, string s) {
        vector<int> answer;
        for (size_t i = 0; i < s.size(); i++) {
            int row = startPos[0], col = startPos[1];
            int count = 0;
            for (size_t j = i; j < s.size(); j++) {
                char move = s[j];
                if (move == 'L') col--;
                else if (move == 'R') col++;
                else if (move == 'U') row--;
                else row++;
                bool inside = row >= 0 && row < n && col >= 0 && col < n;
                if (!inside) break;
                count++;
            }
            answer.push_back(count);
        }
        return answer;
    }
};
