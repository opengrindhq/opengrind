#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxConsecutiveAnswers(string answerKey, int k) {
        int t = 0, f = 0, left = 0, best = 0;
        for (int right = 0; right < (int)answerKey.size(); right++) {
            if (answerKey[right] == 'T') t++;
            else f++;
            while (min(t, f) > k) {
                if (answerKey[left] == 'T') t--;
                else f--;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
