#include <vector>
using namespace std;

class Solution {
public:
    char nextGreatestLetter(vector<char>& letters, char target) {
        int low = 0, high = (int)letters.size();
        while (low < high) {
            int mid = (low + high) / 2;
            char letter = letters[mid];
            if (letter <= target) {
                low = mid + 1;
            } else {
                high = mid;
            }
        }
        // When low runs off the end, no letter is greater than the target, so wrap to the first one.
        return letters[low % (int)letters.size()];
    }
};
