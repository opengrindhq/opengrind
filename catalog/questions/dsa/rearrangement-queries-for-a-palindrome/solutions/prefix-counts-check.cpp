#include <algorithm>
#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePalindromeQueries(string s, vector<vector<int>>& queries) {
        int n = s.size(), half = n / 2;
        // Position i of the first half is paired with position n - 1 - i of the second half.
        // left[k]: how often each letter is in the first k pairs, first half; right[k]: the same for their partners.
        vector<array<int, 26>> left(half + 1), right(half + 1);
        vector<int> bad(half + 1, 0);  // bad[k]: mismatched pairs among the first k
        left[0].fill(0);
        right[0].fill(0);
        for (int i = 0; i < half; i++) {
            char top = s[i], bottom = s[n - 1 - i];
            left[i + 1] = left[i];
            left[i + 1][top - 'a']++;
            right[i + 1] = right[i];
            right[i + 1][bottom - 'a']++;
            bad[i + 1] = bad[i] + (top != bottom);
        }

        vector<bool> answers;
        for (auto& q : queries) {
            int firstLo = q[0], firstHi = q[1] + 1;
            int secondLo = n - 1 - q[3], secondHi = n - q[2];  // the second range, as pairs
            int bothLo = max(firstLo, secondLo);
            int bothHi = max(bothLo, min(firstHi, secondHi));  // equal to bothLo when no pair is shared

            // Pairs that no range touches must already match.
            int firstBad = bad[firstHi] - bad[firstLo];
            int secondBad = bad[secondHi] - bad[secondLo];
            int inReach = firstBad + secondBad - (bad[bothHi] - bad[bothLo]);
            if (inReach != bad[half]) {
                answers.push_back(false);
                continue;
            }

            // What each range holds, minus what it owes to the pairs only it touches.
            bool ok = true;
            for (int k = 0; k < 26 && ok; k++) {
                int firstHas = left[firstHi][k] - left[firstLo][k];
                int firstOwes = right[firstHi][k] - right[firstLo][k] - (right[bothHi][k] - right[bothLo][k]);
                int firstSpare = firstHas - firstOwes;
                int secondHas = right[secondHi][k] - right[secondLo][k];
                int secondOwes = left[secondHi][k] - left[secondLo][k] - (left[bothHi][k] - left[bothLo][k]);
                int secondSpare = secondHas - secondOwes;
                // A count below zero means a range owes a letter it does not hold.
                ok = firstSpare == secondSpare && firstSpare >= 0;
            }
            answers.push_back(ok);
        }
        return answers;
    }
};
