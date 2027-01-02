#include <vector>
using namespace std;

class Solution {
    // The best final score from here, with `rest` still standing and `taken` already removed.
    int explore(const vector<int>& rest, const vector<int>& taken) {
        if (rest.size() <= 2) {
            int total = 0;
            for (int x : taken) total += x;
            return total;
        }
        int last = rest.size() - 1;
        int moves[3][2] = {{0, 1}, {last - 1, last}, {0, last}};
        int best = 0;
        for (int move = 0; move < 3; move++) {
            int i = moves[move][0], j = moves[move][1];
            int first = rest[i], second = rest[j];
            vector<int> kept;
            for (int k = 0; k <= last; k++) {
                if (k != i && k != j) kept.push_back(rest[k]);
            }
            vector<int> removed = taken;
            removed.push_back(first);
            removed.push_back(second);
            int reached = explore(kept, removed);
            if (move == 0 || reached > best) best = reached;
        }
        return best;
    }

public:
    int maxScore(vector<int>& nums) {
        int answer = explore(nums, {});
        return answer;
    }
};
