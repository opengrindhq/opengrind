#include <string>
using namespace std;

class Solution {
public:
    int countCollisions(string directions) {
        // Replay the road: any neighboring pair that crashes now stops both cars, and a stopped car acts as S.
        string cars = directions;
        int total = 0;
        bool changed = true;
        while (changed) {
            int found = 0;
            for (int i = 0; i + 1 < (int)cars.size(); i++) {
                if (cars[i] == 'R' && cars[i + 1] == 'L') {
                    found += 2;
                } else if ((cars[i] == 'R' && cars[i + 1] == 'S') || (cars[i] == 'S' && cars[i + 1] == 'L')) {
                    found += 1;
                } else {
                    continue;
                }
                cars[i] = cars[i + 1] = 'S';
            }
            total += found;
            changed = found > 0;
        }
        return total;
    }
};
