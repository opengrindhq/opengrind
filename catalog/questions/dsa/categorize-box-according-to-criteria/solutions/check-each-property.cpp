#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string categorizeBox(int length, int width, int height, int mass) {
        long long volume = (long long)length * width * height;
        bool bulky = max({length, width, height}) >= 10000 || volume >= 1000000000LL;
        bool heavy = mass >= 100;
        if (bulky && heavy) return "Both";
        if (bulky) return "Bulky";
        if (heavy) return "Heavy";
        return "Neither";
    }
};
