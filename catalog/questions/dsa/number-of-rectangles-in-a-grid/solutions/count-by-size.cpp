#include <vector>
using namespace std;

class Solution {
public:
    long long countRectangles(int rows, int cols) {
        long long total = 0;
        for (int h = 1; h <= rows; h++) {
            for (int w = 1; w <= cols; w++) {
                long long down = rows - h + 1;
                long long across = cols - w + 1;
                long long places = down * across;
                total += places;
            }
        }
        return total;
    }
};
