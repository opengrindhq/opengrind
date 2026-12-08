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
        // Every row nobody touched seats two groups.
        long long total = 2LL * (n - (long long)taken.size());
        for (auto& entry : taken) {
            int seats = entry.second;
            bool leftFree = (seats & LEFT) == 0;
            bool rightFree = (seats & RIGHT) == 0;
            if (leftFree && rightFree) {
                total += 2;
            } else if (leftFree || rightFree || (seats & MIDDLE) == 0) {
                total += 1;
            }
        }
        return (int)total;
    }
};
