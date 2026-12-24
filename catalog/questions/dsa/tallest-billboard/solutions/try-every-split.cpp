#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int tallestBillboard(vector<int>& rods) {
        int n = rods.size();
        int best = 0;
        // Each rod goes on neither post (0), on the first post (1) or on the second post (2).
        vector<int> choice(n, 0);
        while (true) {
            int first = 0, second = 0;
            for (int i = 0; i < n; i++) {
                if (choice[i] == 1) first += rods[i];
                if (choice[i] == 2) second += rods[i];
            }
            if (first == second) best = max(best, first);
            // Move to the next way, as a counter does: the last rod changes fastest.
            int i = n - 1;
            while (i >= 0 && choice[i] == 2) choice[i--] = 0;
            if (i < 0) return best;
            choice[i]++;
        }
    }
};
