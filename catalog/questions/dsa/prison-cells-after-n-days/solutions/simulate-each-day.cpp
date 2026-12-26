#include <vector>
using namespace std;

class Solution {
public:
    vector<int> prisonAfterNDays(vector<int>& cells, int n) {
        vector<int> state = cells;
        for (int day = 0; day < n; day++) {
            // A separate row for the new day, so every cell reads yesterday's values.
            vector<int> nextState(state.size(), 0);
            for (size_t i = 1; i + 1 < state.size(); i++) {
                int left = state[i - 1];
                int right = state[i + 1];
                nextState[i] = left == right ? 1 : 0;
            }
            state = nextState;
        }
        return state;
    }
};
