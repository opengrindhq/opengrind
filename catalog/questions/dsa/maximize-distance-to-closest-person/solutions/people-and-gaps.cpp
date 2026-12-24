#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistToClosest(vector<int>& seats) {
        vector<int> people;
        for (int i = 0; i < (int)seats.size(); i++) {
            if (seats[i] == 1) people.push_back(i);
        }
        // Each end run has one person nearby, so its best seat is the one at the end of the row.
        int before = people.front();
        int after = (int)seats.size() - 1 - people.back();
        int best = max(before, after);
        // Between two neighbouring people, the best seat is halfway.
        for (int k = 1; k < (int)people.size(); k++) {
            int previous = people[k - 1], current = people[k];
            int gap = current - previous;
            int half = gap / 2;
            best = max(best, half);
        }
        return best;
    }
};
