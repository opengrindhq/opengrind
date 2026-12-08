#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countCoins(vector<string>& queries) {
        int count = 0;
        for (const string& q : queries) {
            if (q[0] == '+') count++;
        }
        return count;
    }
};
