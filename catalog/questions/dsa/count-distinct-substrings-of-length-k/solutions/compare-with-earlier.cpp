#include <string>
using namespace std;

class Solution {
public:
    int countDistinctSubstrings(string password, int k) {
        int count = 0;
        for (int i = 0; i + k <= (int)password.size(); i++) {
            string piece = password.substr(i, k);
            int twin = -1;
            for (int j = 0; j < i; j++) {
                if (password.compare(j, k, piece) == 0) {
                    twin = j;
                    break;
                }
            }
            if (twin == -1) {
                count++;
            }
        }
        return count;
    }
};
