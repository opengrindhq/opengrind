#include <string>
using namespace std;

class Solution {
public:
    string toggleDoors(int n) {
        string doors(n, '0');
        for (int i = 1; i * i <= n; i++) {
            doors[i * i - 1] = '1';
        }
        return doors;
    }
};
