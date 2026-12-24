#include <string>
using namespace std;

class Solution {
public:
    string pushDominoes(string dominoes) {
        string state = dominoes;
        int n = state.size();
        while (true) {
            // Every fall in this second is judged by the line as it stood at the start of it.
            string after = state;
            for (int i = 0; i < n; i++) {
                if (state[i] != '.') continue;
                bool fromLeft = i > 0 && state[i - 1] == 'R';
                bool fromRight = i < n - 1 && state[i + 1] == 'L';
                if (fromLeft && !fromRight) after[i] = 'R';
                else if (fromRight && !fromLeft) after[i] = 'L';
            }
            if (after == state) return state;
            state = after;
        }
    }
};
