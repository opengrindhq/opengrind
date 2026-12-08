using namespace std;

class Solution {
public:
    long long coloredCells(int n) {
        long long m = n;
        return 2 * m * m - 2 * m + 1;
    }
};
