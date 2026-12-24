#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    // True when none of the four seats from first on is taken.
    static bool isFree(const unordered_set<int>& seats, int first) {
        for (int seat = first; seat < first + 4; seat++) {
            if (seats.count(seat)) return false;
        }
        return true;
    }

public:
    int maxNumberOfFamilies(int n, vector<vector<int>>& reservedSeats) {
        unordered_map<int, unordered_set<int>> taken;
        for (auto& reserved : reservedSeats) {
            taken[reserved[0]].insert(reserved[1]);
        }
        const unordered_set<int> none;
        int total = 0;
        for (int row = 1; row <= n; row++) {
            auto found = taken.find(row);
            const unordered_set<int>& seats = found == taken.end() ? none : found->second;
            bool leftFree = isFree(seats, 2);
            bool middleFree = isFree(seats, 4);
            bool rightFree = isFree(seats, 6);
            int groups = 0;
            if (leftFree && rightFree) {
                groups = 2;
            } else if (leftFree || middleFree || rightFree) {
                groups = 1;
            }
            total += groups;
        }
        return total;
    }
};
