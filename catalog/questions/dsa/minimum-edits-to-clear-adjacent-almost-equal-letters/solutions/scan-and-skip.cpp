#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int removeAlmostEqualCharacters(string word) {
        int count = 0;
        size_t i = 1;
        while (i < word.size()) {
            char left = word[i - 1], right = word[i];
            int gap = abs(right - left);
            if (gap <= 1) {
                // Change the right letter to one that clashes with neither neighbor. That settles the pair
                // after it too, so the next pair to check starts at the untouched letter beyond.
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        return count;
    }
};
