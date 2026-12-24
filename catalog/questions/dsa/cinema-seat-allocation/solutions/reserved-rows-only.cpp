#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxNumberOfFamilies(int n, vector<vector<int>>& reservedSeats) {
        const int LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5);
        const int MIDDLE = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7);
        const int RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9);
        unordered_map<int, int> taken;
        for (auto& reserved : reservedSeats) {
            taken[reserved[0]] |= 1 << reserved[1];
        }
        int emptyRows = n - (int)taken.size();
        int total = 2 * emptyRows;  // every row nobody touched seats two groups
        for (auto& entry : taken) {
            int seats = entry.second;
            bool leftFree = (seats & LEFT) == 0;
            bool middleFree = (seats & MIDDLE) == 0;
            bool rightFree = (seats & RIGHT) == 0;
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
