#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minEatingSpeed(vector<int>& piles, int h) {
        long long low = 1, high = *max_element(piles.begin(), piles.end());
        while (low < high) {
            long long mid = (low + high) / 2;
            long long hours = 0;
            for (int pile : piles) {
                hours += (pile + mid - 1) / mid;
            }
            if (hours <= h) {
                high = mid;  // mid fits, so every faster speed does too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is too slow, so every slower speed is too
            }
        }
        return (int)low;
    }
};
