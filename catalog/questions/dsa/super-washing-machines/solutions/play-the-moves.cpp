#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinMoves(vector<int>& machines) {
        int n = (int)machines.size();
        long long total = 0;
        for (int count : machines) total += count;
        if (total % n != 0) return -1;
        long long share = total / n;

        // What each machine has to pass to its left and to its right.
        vector<long long> toLeft(n, 0), toRight(n, 0);
        long long have = 0;
        for (int gap = 0; gap < n - 1; gap++) {
            have += machines[gap];              // held by all the machines left of this gap
            long long want = share * (gap + 1); // what those machines must end with
            long long cross = llabs(have - want);
            if (have > want) toRight[gap] = cross;
            else toLeft[gap + 1] = cross;
        }

        vector<long long> held(machines.begin(), machines.end());
        vector<long long> toPass(n);
        for (int i = 0; i < n; i++) toPass[i] = toLeft[i] + toRight[i];
        long long busiest = *max_element(toPass.begin(), toPass.end());
        int moves = 0;
        while (busiest > 0) {
            // Chosen before anything moves: a dress that arrives now can't be passed on until the next move.
            vector<int> givers;
            for (int i = 0; i < n; i++) {
                if (toPass[i] > 0 && held[i] > 0) givers.push_back(i);
            }
            for (int i : givers) {
                held[i]--;
                toPass[i]--;
                if (toRight[i] > 0) {
                    toRight[i]--;
                    held[i + 1]++;
                } else {
                    toLeft[i]--;
                    held[i - 1]++;
                }
            }
            busiest = *max_element(toPass.begin(), toPass.end());
            moves++;
        }
        return moves;
    }
};
