using namespace std;

class Solution {
public:
    long long coloredCells(int n) {
        long long total = 1;  // the first cell
        for (int minute = 2; minute <= n; minute++) {
            long long steps = minute - 1;  // how far the new cells are from the first cell
            long long added = 4 * steps;
            total += added;
        }
        return total;
    }
};
