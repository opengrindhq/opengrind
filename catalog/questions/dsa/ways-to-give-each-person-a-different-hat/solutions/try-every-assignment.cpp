#include <vector>
using namespace std;

class Solution {
    vector<bool> taken = vector<bool>(41, false);

    long long place(vector<vector<int>>& hats, int person) {
        if (person == (int)hats.size()) return 1;
        long long total = 0;
        for (int hat : hats[person]) {
            if (!taken[hat]) {
                taken[hat] = true;
                total += place(hats, person + 1);
                taken[hat] = false;
            }
        }
        return total;
    }

public:
    int numberWays(vector<vector<int>>& hats) {
        return (int)(place(hats, 0) % 1000000007LL);
    }
};
