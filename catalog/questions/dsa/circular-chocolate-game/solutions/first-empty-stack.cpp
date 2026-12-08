#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string chocolateWinner(vector<int>& stacks) {
        int first = 0;
        for (int i = 1; i < (int)stacks.size(); i++) {
            if (stacks[i] < stacks[first]) first = i;
        }
        long long turn = (long long)stacks[first] * stacks.size() + first;
        return turn % 2 == 1 ? "Alice" : "Bob";
    }
};
