#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string chocolateWinner(vector<int>& stacks) {
        int first = 0;
        int fewest = stacks[0];
        for (int i = 1; i < (int)stacks.size(); i++) {
            if (stacks[i] < fewest) {
                first = i;
                fewest = stacks[i];
            }
        }
        long long lapTurns = (long long)fewest * (long long)stacks.size();
        long long turn = lapTurns + first;
        string winner = turn % 2 == 1 ? "Alice" : "Bob";
        return winner;
    }
};
