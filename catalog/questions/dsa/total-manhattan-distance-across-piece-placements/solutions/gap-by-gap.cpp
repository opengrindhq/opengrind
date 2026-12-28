using namespace std;

class Solution {
public:
    int distanceSum(int m, int n, int k) {
        const long long mod = 1000000007LL;
        long long rows = m, columns = n;
        long long pairTotal = 0;
        for (long long rowGap = 1; rowGap < rows; rowGap++) {
            long long rowPairs = rows - rowGap;                 // pairs of rows this far apart
            long long cellPairs = rowPairs * columns * columns; // any column at each end
            long long adds = rowGap * cellPairs;
            pairTotal += adds;
        }
        for (long long columnGap = 1; columnGap < columns; columnGap++) {
            long long columnPairs = columns - columnGap;  // pairs of columns this far apart
            long long cellPairs = columnPairs * rows * rows; // any row at each end
            long long adds = columnGap * cellPairs;
            pairTotal += adds;
        }

        // Two pieces sit on a pair of cells. The rest go on the free cells: C(freeCells, rest) ways.
        long long freeCells = rows * columns - 2, rest = k - 2;
        long long top = 1, bottom = 1;
        for (long long i = 0; i < rest; i++) {
            top = top * (freeCells - i) % mod;
            bottom = bottom * (i + 1) % mod;
        }
        long long ways = top * power(bottom, mod - 2, mod) % mod;
        return (int)(pairTotal % mod * ways % mod);
    }

private:
    long long power(long long base, long long exponent, long long mod) {
        long long result = 1;
        while (exponent > 0) {
            if (exponent & 1) result = result * base % mod;
            base = base * base % mod;
            exponent >>= 1;
        }
        return result;
    }
};
