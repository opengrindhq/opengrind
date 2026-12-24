#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string reverseStr(string s, int k) {
        string letters = s;
        int n = letters.size();
        for (int start = 0; start < n; start += 2 * k) {
            // The flipped stretch stops after k letters, or at the string's end if that comes first.
            int end = min(start + k, n);
            int left = start, right = end - 1;
            while (left < right) {
                char first = letters[left], last = letters[right];
                letters[left] = last;
                letters[right] = first;
                left++;
                right--;
            }
        }
        return letters;
    }
};
