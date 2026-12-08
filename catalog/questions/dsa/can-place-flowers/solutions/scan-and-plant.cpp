#include <vector>
using namespace std;

class Solution {
public:
    bool canPlaceFlowers(vector<int>& flowerbed, int n) {
        int planted = 0;
        bool prevTaken = false;
        int size = (int)flowerbed.size();
        for (int i = 0; i < size; i++) {
            bool nextTaken = i + 1 < size && flowerbed[i + 1] == 1;
            if (flowerbed[i] == 0 && !prevTaken && !nextTaken) {
                planted++;
                prevTaken = true;
            } else {
                prevTaken = flowerbed[i] == 1;
            }
        }
        return planted >= n;
    }
};
