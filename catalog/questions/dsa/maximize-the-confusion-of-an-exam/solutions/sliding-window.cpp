#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxConsecutiveAnswers(string answerKey, int k) {
        int t = 0, f = 0, left = 0, best = 0;
        for (int right = 0; right < (int)answerKey.size(); right++) {
            char ch = answerKey[right];
            if (ch == 'T') t++;
            else f++;
            int changes = min(t, f);  // turn the letter there is less of into the other
            while (changes > k) {
                if (answerKey[left] == 'T') t--;
                else f--;
                left++;
                changes = min(t, f);
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
