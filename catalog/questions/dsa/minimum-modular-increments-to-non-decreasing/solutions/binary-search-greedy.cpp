#include <vector>
using namespace std;

class Solution {
public:
    int minIncrements(int modulus, vector<int>& values) {
        int low = 0, high = modulus - 1;
        while (low < high) {
            int mid = low + (high - low) / 2;
            // With at most mid bumps each, can the values land in order?
            bool works = true;
            int floor = 0;  // the lowest number the next value may land on
            for (int value : values) {
                // Bumps from value to the floor. Adding modulus keeps the remainder from going negative.
                int need = (floor - value + modulus) % modulus;
                if (need <= mid) continue;  // it lands on the floor
                if (value > floor) {
                    floor = value;  // it can't reach the floor, so it stays and raises it
                } else {
                    works = false;  // it is below the floor and can't climb that far
                    break;
                }
            }
            if (works) high = mid;  // every larger limit works too; mid may still be the smallest
            else low = mid + 1;     // mid is too small, so every smaller limit is too
        }
        return low;
    }
};
