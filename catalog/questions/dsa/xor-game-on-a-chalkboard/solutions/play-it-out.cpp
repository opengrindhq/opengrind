#include <vector>
using namespace std;

class Solution {
    bool moverWins(const vector<int>& board) {
        int total = 0;
        for (int x : board) total ^= x;
        if (total == 0) return true;
        for (size_t i = 0; i < board.size(); i++) {
            vector<int> rest = board;
            rest.erase(rest.begin() + i);
            bool otherWins = moverWins(rest);
            if (!otherWins) return true;
        }
        return false;
    }

public:
    bool xorGame(vector<int>& nums) {
        return moverWins(nums);
    }
};
