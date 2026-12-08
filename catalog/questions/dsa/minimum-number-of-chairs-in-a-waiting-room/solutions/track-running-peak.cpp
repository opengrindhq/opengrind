#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumChairs(string s) {
        int occupied = 0, most = 0;
        for (char event : s) {
            if (event == 'E') {
                occupied++;
                most = max(most, occupied);
            } else {
                occupied--;
            }
        }
        return most;
    }
};
