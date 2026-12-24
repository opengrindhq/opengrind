#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistToClosest(vector<int>& seats) {
        int n = seats.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            if (seats[i] == 1) continue;
            int person = -1; // the nearest person found so far
            for (int j = 0; j < n; j++) {
                if (seats[j] == 1 && (person == -1 || abs(i - j) < abs(i - person))) {
                    person = j;
                }
            }
            int nearest = abs(i - person);
            best = max(best, nearest);
        }
        return best;
    }
};
