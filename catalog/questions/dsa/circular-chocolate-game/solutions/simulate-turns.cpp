#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string chocolateWinner(vector<int>& stacks) {
        vector<int> left = stacks;
        int pointer = 0;
        long long turn = 0;
        while (true) {
            string player = turn % 2 == 0 ? "Alice" : "Bob";
            if (left[pointer] == 0) return player == "Alice" ? "Bob" : "Alice";
            left[pointer]--;
            turn++;
            pointer = (pointer + 1) % (int)left.size();
        }
    }
};
