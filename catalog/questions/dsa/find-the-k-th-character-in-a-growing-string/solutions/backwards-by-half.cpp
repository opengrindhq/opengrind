#include <vector>
using namespace std;

class Solution {
public:
    char kthCharacter(long long k, vector<int>& operations) {
        long long index = k - 1;  // zero-based position
        int shifts = 0;
        // Before operation i the word has 2^i letters. A position in the newer half came from the older half,
        // shifted once more when the operation was a 1.
        for (int i = (int)operations.size() - 1; i >= 0; i--) {
            if (i < 62 && index >= (1LL << i)) {
                index -= 1LL << i;
                if (operations[i] == 1) shifts++;
            }
        }
        return (char)('a' + shifts % 26);
    }
};
