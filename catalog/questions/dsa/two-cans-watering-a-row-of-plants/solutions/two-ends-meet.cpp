#include <vector>
using namespace std;

class Solution {
public:
    int minimumRefill(vector<int>& plants, int capacityA, int capacityB) {
        int left = 0, right = (int)plants.size() - 1;
        int waterA = capacityA, waterB = capacityB;
        int refills = 0;
        while (left < right) {
            if (waterA < plants[left]) {
                waterA = capacityA;
                refills++;
            }
            waterA -= plants[left];
            left++;
            if (waterB < plants[right]) {
                waterB = capacityB;
                refills++;
            }
            waterB -= plants[right];
            right--;
        }
        if (left == right) {
            // Both reach the last plant: the can with more water waters it, and Ann wins a tie.
            int need = plants[left];
            if (waterA >= waterB) {
                if (waterA < need) {
                    refills++;
                }
            } else if (waterB < need) {
                refills++;
            }
        }
        return refills;
    }
};
