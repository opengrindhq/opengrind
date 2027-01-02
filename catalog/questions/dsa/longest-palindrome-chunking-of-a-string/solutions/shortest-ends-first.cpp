#include <string>
using namespace std;

class Solution {
public:
    int longestDecomposition(string text) {
        int left = 0, right = text.size();  // the letters from left up to, not including, right are still uncut
        int size = 1;
        int count = 0;
        while (left < right) {
            if (size > (right - left) / 2) {
                count += 1;  // no two ends match, so what is left is one piece
                break;
            }
            string first = text.substr(left, size);
            string last = text.substr(right - size, size);
            if (first == last) {
                count += 2;
                left += size;
                right -= size;
                size = 1;
            } else {
                size += 1;
            }
        }
        return count;
    }
};
