#include <vector>
using namespace std;

class Solution {
public:
    char winningTeam(vector<char>& outcomes) {
        int winsA = 0, winsB = 0;
        for (char outcome : outcomes) {
            if (outcome == 'A') winsA++;
            else winsB++;
        }
        return winsA > winsB ? 'A' : 'B';
    }
};
