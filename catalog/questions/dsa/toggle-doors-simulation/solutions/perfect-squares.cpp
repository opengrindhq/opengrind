#include <string>
using namespace std;

class Solution {
public:
    string toggleDoors(int n) {
        // Only the doors numbered 1 * 1, 2 * 2, 3 * 3 and so on end open.
        string doors(n, '0');
        int i = 1;
        int square = 1;
        while (square <= n) {
            doors[square - 1] = '1';
            i++;
            square = i * i;
        }
        return doors;
    }
};
