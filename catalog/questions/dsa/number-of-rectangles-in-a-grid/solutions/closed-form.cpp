#include <vector>
using namespace std;

class Solution {
public:
    long long countRectangles(int rows, int cols) {
        long long horizontal = (long long)(rows + 1) * rows / 2;
        long long vertical = (long long)(cols + 1) * cols / 2;
        return horizontal * vertical;
    }
};
