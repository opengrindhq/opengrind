#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool aliceWins(vector<int>& stones) {
        for (int first = 2; first >= 1; first--) {  // Alice opens with a stone this far over a multiple of 3
            vector<vector<int>> piles(3);
            for (int value : stones) piles[value % 3].push_back(value);
            string player = "Alice", other = "Bob";
            long long total = 0;
            int left = stones.size(), kind = first;
            while (!piles[kind].empty()) {
                int stone = piles[kind].back();
                piles[kind].pop_back();
                total += stone;
                left--;
                swap(player, other);
                int over = total % 3;
                kind = piles[over].empty() ? 0 : over;  // the one safe group, or a spare
            }
            // `player` has no safe stone. That loses only if a stone is left to take.
            if (left > 0 && player == "Bob") return true;
        }
        return false;
    }
};
