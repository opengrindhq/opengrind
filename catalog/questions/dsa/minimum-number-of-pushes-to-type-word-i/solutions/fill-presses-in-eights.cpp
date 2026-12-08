#include <string>
using namespace std;

class Solution {
public:
    int minimumPushes(string word) {
        int total = 0;
        for (int i = 0; i < (int)word.size(); i++) {
            total += i / 8 + 1;
        }
        return total;
    }
};
