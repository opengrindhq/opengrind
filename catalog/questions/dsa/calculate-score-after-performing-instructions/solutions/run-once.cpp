#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int calculateScore(vector<string>& instructions, vector<int>& values) {
        int n = instructions.size();
        vector<bool> visited(n, false);
        int score = 0;
        int i = 0;
        while (i >= 0 && i < n && !visited[i]) {
            visited[i] = true;
            if (instructions[i] == "add") {
                score += values[i];
                i++;
            } else {
                i += values[i];
            }
        }
        return score;
    }
};
