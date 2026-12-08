#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> constructRectangle(int area) {
        int width = (int)sqrt((double)area);
        while (area % width != 0) width--;
        return {area / width, width};
    }
};
