#include <vector>
using namespace std;

class Solution {
    // Puts `count` faces that add up to `remaining` at the end of `found`, or says there are none.
    bool fill(int count, int remaining, vector<int>& found) {
        if (count == 0) return remaining == 0;
        for (int face = 1; face <= 6; face++) {
            found.push_back(face);
            if (fill(count - 1, remaining - face, found)) return true;
            found.pop_back();
        }
        return false;
    }

public:
    vector<int> missingRolls(vector<int>& rolls, int mean, int n) {
        int known = 0;
        for (int roll : rolls) known += roll;
        int needed = mean * ((int)rolls.size() + n) - known;
        vector<int> found;
        fill(n, needed, found);
        return found;
    }
};
