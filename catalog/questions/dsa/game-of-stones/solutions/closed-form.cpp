#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> gameOfStones(vector<int>& stones) {
        vector<string> answers;
        for (int n : stones) {
            answers.push_back(n == 3 ? "Second" : "First");
        }
        return answers;
    }
};
