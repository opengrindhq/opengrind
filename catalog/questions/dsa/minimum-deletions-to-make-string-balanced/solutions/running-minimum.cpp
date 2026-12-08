#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumDeletions(string s) {
        int deletions = 0;
        int bSeen = 0;
        for (char ch : s) {
            if (ch == 'b') {
                bSeen++;
            } else {
                deletions = min(deletions + 1, bSeen);
            }
        }
        return deletions;
    }
};
