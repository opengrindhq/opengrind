#include <vector>
using namespace std;

class Solution {
public:
    int minimumLevels(vector<int>& possible) {
        int n = (int)possible.size();
        vector<int> points(n);
        int total = 0;
        for (int i = 0; i < n; i++) {
            points[i] = possible[i] ? 1 : -1;
            total += points[i];
        }
        // Bob's score is total - alice, so Alice is ahead when 2 * alice > total.
        int alice = 0;
        for (int played = 1; played < n; played++) {
            alice += points[played - 1];
            if (2 * alice > total) return played;
        }
        return -1;
    }
};
