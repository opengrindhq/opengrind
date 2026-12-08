#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long appealSum(string s) {
        vector<int> lastSeen(26, -1);
        long long endingHere = 0, total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            int c = s[i] - 'a';
            // Substrings that start after the last copy of this letter gain it as a new distinct letter.
            endingHere += i - lastSeen[c];
            lastSeen[c] = i;
            total += endingHere;
        }
        return total;
    }
};
